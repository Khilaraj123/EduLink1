import { Server, Socket } from "socket.io";
import { RouterManager } from "../mediasoup/RouterManager.js";

// Basic mediasoup config fallback
const webRtcTransportConfig = {
    listenIps: [
        {
            ip: process.env.MEDIASOUP_LISTEN_IP || "0.0.0.0",
            announcedIp: process.env.MEDIASOUP_ANNOUNCED_IP || "127.0.0.1"
        }
    ],
    initialAvailableOutgoingBitrate: 1000000,
    minimumAvailableOutgoingBitrate: 600000,
    maxSctpMessageSize: 262144,
    enableUdp: true,
    enableTcp: true,
    preferUdp: true
};

export function registerProducerHandlers(io: Server, socket: Socket) {
    socket.on("create-webrtc-transport", async (data, callback) => {
        try {
            const { roomId, peerId } = socket.data;
            if (!roomId || !peerId) {
                return callback({ error: "Not joined to a room" });
            }

            const room = RouterManager.getRoom(roomId);
            if (!room) {
                return callback({ error: "Room not found" });
            }

            const peer = room.getPeer(peerId);
            if (!peer) {
                return callback({ error: "Peer not found" });
            }

            // Create mediasoup WebRtcTransport
            const transport = await room.router.createWebRtcTransport(webRtcTransportConfig as any);

            peer.addTransport(transport);

            callback({
                params: {
                    id: transport.id,
                    iceParameters: transport.iceParameters,
                    iceCandidates: transport.iceCandidates,
                    dtlsParameters: transport.dtlsParameters
                }
            });
        } catch (error: any) {
            callback({ error: error.message });
        }
    });

    socket.on("connect-webrtc-transport", async (data, callback) => {
        try {
            const { transportId, dtlsParameters } = data;
            const { roomId, peerId } = socket.data;

            const room = RouterManager.getRoom(roomId);
            const peer = room?.getPeer(peerId);
            const transport = peer?.getTransport(transportId);

            if (!transport) {
                return callback({ error: "Transport not found" });
            }

            await transport.connect({ dtlsParameters });
            callback({ connected: true });
        } catch (error: any) {
            callback({ error: error.message });
        }
    });

    socket.on("produce", async (data, callback) => {
        try {
            const { transportId, kind, rtpParameters, appData } = data;
            const { roomId, peerId } = socket.data;

            const room = RouterManager.getRoom(roomId);
            const peer = room?.getPeer(peerId);
            const transport = peer?.getTransport(transportId);

            if (!transport) {
                return callback({ error: "Transport not found" });
            }

            const producer = await transport.produce({
                kind,
                rtpParameters,
                appData: { ...appData, peerId }
            });

            peer?.addProducer(producer);

            // Notify others in the room
            socket.to(roomId).emit("new-producer", {
                producerId: producer.id,
                peerId,
                kind
            });

            callback({ id: producer.id });
        } catch (error: any) {
            callback({ error: error.message });
        }
    });
}
