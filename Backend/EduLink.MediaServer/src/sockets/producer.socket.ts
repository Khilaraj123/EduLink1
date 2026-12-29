import { Server, Socket } from "socket.io";
import { types as mediasoupTypes } from "mediasoup";
import { RouterManager } from "../mediasoup/RouterManager.js";

function safeCallback(callback: unknown, payload: unknown) {
    if (typeof callback === "function") {
        (callback as (res: unknown) => void)(payload);
    }
}

function getWebRtcTransportOptions(): mediasoupTypes.WebRtcTransportOptions {
    return {
        listenInfos: [
            {
                protocol: "udp",
                ip: process.env.MEDIASOUP_LISTEN_IP || "0.0.0.0",
                announcedAddress: process.env.MEDIASOUP_ANNOUNCED_IP || "127.0.0.1"
            },
            {
                protocol: "tcp",
                ip: process.env.MEDIASOUP_LISTEN_IP || "0.0.0.0",
                announcedAddress: process.env.MEDIASOUP_ANNOUNCED_IP || "127.0.0.1"
            }
        ],
        initialAvailableOutgoingBitrate: 1000000,
        sctpSendBufferSize: 262144
    };
}

export function registerProducerHandlers(_io: Server, socket: Socket) {
    socket.on("create-webrtc-transport", async (_data: unknown, callback: unknown) => {
        try {
            const { roomId, peerId } = socket.data;
            if (!roomId || !peerId) {
                return safeCallback(callback, { error: "Not joined to a room" });
            }

            const room = RouterManager.getRoom(roomId);
            if (!room) {
                return safeCallback(callback, { error: "Room not found" });
            }

            const peer = room.getPeer(peerId);
            if (!peer) {
                return safeCallback(callback, { error: "Peer not found" });
            }

            const transport = await room.router.createWebRtcTransport(getWebRtcTransportOptions());

            transport.on("dtlsstatechange", (dtlsState) => {
                if (dtlsState === "closed") {
                    transport.close();
                }
            });
            transport.on("@close", () => {
                peer.transports.delete(transport.id);
                peer.connectedTransports.delete(transport.id);
            });

            peer.addTransport(transport);

            safeCallback(callback, {
                params: {
                    id: transport.id,
                    iceParameters: transport.iceParameters,
                    iceCandidates: transport.iceCandidates,
                    dtlsParameters: transport.dtlsParameters
                }
            });
        } catch (error: unknown) {
            const message = error instanceof Error ? error.message : "Failed to create transport";
            safeCallback(callback, { error: message });
        }
    });

    socket.on("connect-webrtc-transport", async (data: unknown, callback: unknown) => {
        try {
            if (!data || typeof data !== "object") {
                return safeCallback(callback, { error: "Invalid payload" });
            }

            const { transportId, dtlsParameters } = data as {
                transportId?: string;
                dtlsParameters?: mediasoupTypes.DtlsParameters;
            };
            if (!transportId || !dtlsParameters) {
                return safeCallback(callback, { error: "transportId and dtlsParameters are required" });
            }

            const { roomId, peerId } = socket.data;
            const room = RouterManager.getRoom(roomId);
            const peer = room?.getPeer(peerId);
            const transport = peer?.getTransport(transportId);

            if (!peer || !transport) {
                return safeCallback(callback, { error: "Transport not found" });
            }

            if (peer.connectedTransports.has(transportId)) {
                return safeCallback(callback, { error: "Transport is already connected" });
            }

            await transport.connect({ dtlsParameters });
            peer.connectedTransports.add(transportId);
            safeCallback(callback, { connected: true });
        } catch (error: unknown) {
            const message = error instanceof Error ? error.message : "Failed to connect transport";
            safeCallback(callback, { error: message });
        }
    });

    socket.on("produce", async (data: unknown, callback: unknown) => {
        try {
            if (!data || typeof data !== "object") {
                return safeCallback(callback, { error: "Invalid payload" });
            }

            const { transportId, kind, rtpParameters, appData } = data as {
                transportId?: string;
                kind?: mediasoupTypes.MediaKind;
                rtpParameters?: mediasoupTypes.RtpParameters;
                appData?: Record<string, unknown>;
            };

            if (!transportId || (kind !== "audio" && kind !== "video") || !rtpParameters) {
                return safeCallback(callback, { error: "transportId, valid kind, and rtpParameters are required" });
            }

            const { roomId, peerId } = socket.data;
            const room = RouterManager.getRoom(roomId);
            const peer = room?.getPeer(peerId);
            const transport = peer?.getTransport(transportId);

            if (!peer || !transport) {
                return safeCallback(callback, { error: "Transport not found" });
            }

            const safeAppData = appData && typeof appData === "object" ? appData : {};
            const producer = await transport.produce({
                kind,
                rtpParameters,
                appData: { ...safeAppData, peerId }
            });

            producer.on("transportclose", () => {
                peer.producers.delete(producer.id);
                socket.to(roomId).emit("producer-closed", { producerId: producer.id, peerId });
            });

            peer.addProducer(producer);

            socket.to(roomId).emit("new-producer", {
                producerId: producer.id,
                peerId,
                kind
            });

            safeCallback(callback, { id: producer.id });
        } catch (error: unknown) {
            const message = error instanceof Error ? error.message : "Failed to produce";
            safeCallback(callback, { error: message });
        }
    });

    socket.on("close-producer", (data: unknown, callback: unknown) => {
        try {
            if (!data || typeof data !== "object") {
                return safeCallback(callback, { error: "Invalid payload" });
            }

            const { producerId } = data as { producerId?: string };
            if (!producerId) {
                return safeCallback(callback, { error: "producerId is required" });
            }

            const { roomId, peerId } = socket.data;
            const room = RouterManager.getRoom(roomId);
            const peer = room?.getPeer(peerId);
            const producer = peer?.getProducer(producerId);

            if (!peer || !producer) {
                return safeCallback(callback, { error: "Producer not found" });
            }

            producer.close();
            peer.producers.delete(producerId);
            socket.to(roomId).emit("producer-closed", { producerId, peerId });
            safeCallback(callback, { closed: true });
        } catch (error: unknown) {
            const message = error instanceof Error ? error.message : "Failed to close producer";
            safeCallback(callback, { error: message });
        }
    });
}
