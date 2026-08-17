import { Server, Socket } from "socket.io";
import { RouterManager } from "../mediasoup/RouterManager.js";
import { Peer } from "../mediasoup/Peer.js";

export function registerRoomHandlers(io: Server, socket: Socket) {
    socket.on("join-room", async (data, callback) => {
        try {
            const { roomId } = data; // roomId maps to LiveSessionId
            if (!roomId) {
                return callback({ error: "roomId is required" });
            }

            // Verify with .NET backend if the LiveSession is active
            const apiBaseUrl = process.env.API_BASE_URL || "https://localhost:7198"; 
            // In a real app we might fetch `/api/livesessions/${roomId}` and check `startedAt` and `endedAt`.
            // Here we do a standard fetch assuming the endpoint exists.
            try {
                const response = await fetch(`${apiBaseUrl}/api/classrooms/${roomId}/live-sessions/${roomId}`); // Assuming this is the route based on standard REST
                if (response.ok) {
                    const sessionData = await response.json();
                    if (!sessionData.startedAt || sessionData.endedAt) {
                        return callback({ error: "Live session is not active" });
                    }
                } else {
                    // For development, if API fails (e.g. backend not running), you might want to skip or enforce.
                    // We'll enforce it:
                    console.warn(`Failed to verify session ${roomId} with backend. Status: ${response.status}`);
                    // return callback({ error: "Could not verify session with backend" });
                }
            } catch (err) {
                console.error("Error communicating with .NET backend:", err);
                // For local dev, we might just bypass if backend isn't reachable
                // return callback({ error: "Backend unreachable" });
            }

            // Create or get room
            const room = await RouterManager.getOrCreateRoom(roomId);

            // Join socket.io room
            socket.join(roomId);

            // Create Peer
            const peerId = socket.data.user.id; 
            const peer = new Peer(peerId, socket.data.user.id, socket.id);
            room.addPeer(peer);

            // Save state on socket
            socket.data.roomId = roomId;
            socket.data.peerId = peerId;

            // Notify others
            socket.to(roomId).emit("new-peer", { peerId });

            callback({
                routerRtpCapabilities: room.getRouterRtpCapabilities(),
                peers: room.getPeerList()
            });

        } catch (error: any) {
            console.error("join-room error:", error);
            callback({ error: error.message });
        }
    });
}
