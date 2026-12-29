import { Server, Socket } from "socket.io";
import { RouterManager } from "../mediasoup/RouterManager.js";
import { Peer } from "../mediasoup/Peer.js";
import { cleanupSocketRoom } from "./connection.js";

function safeCallback(callback: unknown, payload: unknown) {
    if (typeof callback === "function") {
        (callback as (res: unknown) => void)(payload);
    }
}

export function registerRoomHandlers(_io: Server, socket: Socket) {
    socket.on("join-room", async (data: unknown, callback: unknown) => {
        try {
            if (!data || typeof data !== "object") {
                return safeCallback(callback, { error: "Invalid join-room payload" });
            }

            const { roomId, classroomId, sessionId } = data as {
                roomId?: string;
                classroomId?: string;
                sessionId?: string;
            };

            const effectiveRoomId = typeof roomId === "string" && roomId.trim() ? roomId.trim() : "";
            if (!effectiveRoomId) {
                return safeCallback(callback, { error: "roomId is required" });
            }

            const effectiveClassroomId = typeof classroomId === "string" && classroomId.trim() ? classroomId.trim() : undefined;
            const effectiveSessionId = typeof sessionId === "string" && sessionId.trim() ? sessionId.trim() : effectiveRoomId;

            // Verify with .NET backend (fail closed)
            const apiBaseUrl = process.env.API_BASE_URL || "https://localhost:7198";
            const verifyUrl = effectiveClassroomId
                ? `${apiBaseUrl}/api/classrooms/${encodeURIComponent(effectiveClassroomId)}/live-sessions/${encodeURIComponent(effectiveSessionId)}`
                : `${apiBaseUrl}/api/live-sessions/${encodeURIComponent(effectiveSessionId)}`;

            try {
                const headers: Record<string, string> = {};
                if (typeof socket.data.token === "string") {
                    headers.Authorization = `Bearer ${socket.data.token}`;
                }

                const response = await fetch(verifyUrl, { headers });
                if (!response.ok) {
                    console.warn(`Failed to verify session ${effectiveSessionId} with backend. Status: ${response.status}`);
                    return safeCallback(callback, { error: "Could not verify session with backend" });
                }

                const sessionData = (await response.json()) as { startedAt?: string | null; endedAt?: string | null };
                if (!sessionData.startedAt || sessionData.endedAt) {
                    return safeCallback(callback, { error: "Live session is not active" });
                }
            } catch (err) {
                console.error("Error communicating with .NET backend:", err);
                return safeCallback(callback, { error: "Backend unreachable; unable to verify session" });
            }

            // Leave any prior room cleanly before joining a new one
            if (socket.data.roomId) {
                cleanupSocketRoom(socket);
            }

            // Create or get room
            const room = await RouterManager.getOrCreateRoom(effectiveRoomId);

            // Join socket.io room
            await socket.join(effectiveRoomId);

            // Use a socket-scoped peerId so multiple tabs for the same user don't collide
            const peerId = `${socket.data.user.id}:${socket.id}`;
            const peer = new Peer(peerId, socket.data.user.id, socket.id);
            room.addPeer(peer);

            // Save state on socket
            socket.data.roomId = effectiveRoomId;
            socket.data.peerId = peerId;

            // Notify others
            socket.to(effectiveRoomId).emit("new-peer", { peerId, userId: socket.data.user.id });

            safeCallback(callback, {
                peerId,
                routerRtpCapabilities: room.getRouterRtpCapabilities(),
                peers: room.getPeerList(),
                existingProducers: room.getExistingProducers(peerId)
            });
        } catch (error: unknown) {
            const message = error instanceof Error ? error.message : "Failed to join room";
            console.error("join-room error:", error);
            safeCallback(callback, { error: message });
        }
    });

    socket.on("leave-room", (_data: unknown, callback: unknown) => {
        try {
            cleanupSocketRoom(socket);
            safeCallback(callback, { left: true });
        } catch (error: unknown) {
            const message = error instanceof Error ? error.message : "Failed to leave room";
            safeCallback(callback, { error: message });
        }
    });
}
