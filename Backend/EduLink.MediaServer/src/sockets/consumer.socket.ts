import { Server, Socket } from "socket.io";
import { RouterManager } from "../mediasoup/RouterManager.js";

export function registerConsumerHandlers(io: Server, socket: Socket) {
    socket.on("consume", async (data, callback) => {
        try {
            const { transportId, producerId, rtpCapabilities } = data;
            const { roomId, peerId } = socket.data;

            const room = RouterManager.getRoom(roomId);
            if (!room) return callback({ error: "Room not found" });

            const peer = room.getPeer(peerId);
            if (!peer) return callback({ error: "Peer not found" });

            const transport = peer.getTransport(transportId);
            if (!transport) return callback({ error: "Transport not found" });

            // Check if router can consume
            if (!room.router.canConsume({ producerId, rtpCapabilities })) {
                return callback({ error: "Cannot consume this producer" });
            }

            // Create Consumer
            const consumer = await transport.consume({
                producerId,
                rtpCapabilities,
                paused: true // Must be paused initially
            });

            peer.addConsumer(consumer);

            // Handle consumer closed by producer
            consumer.on("producerclose", () => {
                socket.emit("consumer-closed", { consumerId: consumer.id });
                peer.consumers.delete(consumer.id);
            });

            callback({
                params: {
                    id: consumer.id,
                    producerId: consumer.producerId,
                    kind: consumer.kind,
                    rtpParameters: consumer.rtpParameters
                }
            });
        } catch (error: any) {
            callback({ error: error.message });
        }
    });

    socket.on("resume-consumer", async (data, callback) => {
        try {
            const { consumerId } = data;
            const { roomId, peerId } = socket.data;

            const room = RouterManager.getRoom(roomId);
            const peer = room?.getPeer(peerId);
            const consumer = peer?.getConsumer(consumerId);

            if (!consumer) {
                return callback({ error: "Consumer not found" });
            }

            await consumer.resume();
            callback({ resumed: true });
        } catch (error: any) {
            callback({ error: error.message });
        }
    });

    socket.on("pause-consumer", async (data, callback) => {
        try {
            const { consumerId } = data;
            const { roomId, peerId } = socket.data;

            const room = RouterManager.getRoom(roomId);
            const peer = room?.getPeer(peerId);
            const consumer = peer?.getConsumer(consumerId);

            if (!consumer) {
                return callback({ error: "Consumer not found" });
            }

            await consumer.pause();
            callback({ paused: true });
        } catch (error: any) {
            callback({ error: error.message });
        }
    });
}
