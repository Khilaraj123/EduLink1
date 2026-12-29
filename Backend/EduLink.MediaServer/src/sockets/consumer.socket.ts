import { Server, Socket } from "socket.io";
import { types as mediasoupTypes } from "mediasoup";
import { RouterManager } from "../mediasoup/RouterManager.js";

function safeCallback(callback: unknown, payload: unknown) {
    if (typeof callback === "function") {
        (callback as (res: unknown) => void)(payload);
    }
}

export function registerConsumerHandlers(_io: Server, socket: Socket) {
    socket.on("consume", async (data: unknown, callback: unknown) => {
        try {
            if (!data || typeof data !== "object") {
                return safeCallback(callback, { error: "Invalid payload" });
            }

            const { transportId, producerId, rtpCapabilities } = data as {
                transportId?: string;
                producerId?: string;
                rtpCapabilities?: mediasoupTypes.RtpCapabilities;
            };

            if (!transportId || !producerId || !rtpCapabilities) {
                return safeCallback(callback, { error: "transportId, producerId, and rtpCapabilities are required" });
            }

            const { roomId, peerId } = socket.data;
            const room = RouterManager.getRoom(roomId);
            if (!room) return safeCallback(callback, { error: "Room not found" });

            const peer = room.getPeer(peerId);
            if (!peer) return safeCallback(callback, { error: "Peer not found" });

            const transport = peer.getTransport(transportId);
            if (!transport) return safeCallback(callback, { error: "Transport not found" });

            if (!room.router.canConsume({ producerId, rtpCapabilities })) {
                return safeCallback(callback, { error: "Cannot consume this producer" });
            }

            const consumer = await transport.consume({
                producerId,
                rtpCapabilities,
                paused: true
            });

            // Re-verify peer is still present after async consume
            const activeRoom = RouterManager.getRoom(roomId);
            const activePeer = activeRoom?.getPeer(peerId);
            if (!activePeer || transport.closed) {
                consumer.close();
                return safeCallback(callback, { error: "Peer disconnected while creating consumer" });
            }

            activePeer.addConsumer(consumer);

            consumer.on("producerclose", () => {
                socket.emit("consumer-closed", { consumerId: consumer.id });
                activePeer.consumers.delete(consumer.id);
            });

            consumer.on("transportclose", () => {
                activePeer.consumers.delete(consumer.id);
            });

            safeCallback(callback, {
                params: {
                    id: consumer.id,
                    producerId: consumer.producerId,
                    kind: consumer.kind,
                    rtpParameters: consumer.rtpParameters
                }
            });
        } catch (error: unknown) {
            const message = error instanceof Error ? error.message : "Failed to consume";
            safeCallback(callback, { error: message });
        }
    });

    socket.on("resume-consumer", async (data: unknown, callback: unknown) => {
        try {
            if (!data || typeof data !== "object") {
                return safeCallback(callback, { error: "Invalid payload" });
            }

            const { consumerId } = data as { consumerId?: string };
            if (!consumerId) {
                return safeCallback(callback, { error: "consumerId is required" });
            }

            const { roomId, peerId } = socket.data;
            const room = RouterManager.getRoom(roomId);
            const peer = room?.getPeer(peerId);
            const consumer = peer?.getConsumer(consumerId);

            if (!consumer) {
                return safeCallback(callback, { error: "Consumer not found" });
            }

            await consumer.resume();
            safeCallback(callback, { resumed: true });
        } catch (error: unknown) {
            const message = error instanceof Error ? error.message : "Failed to resume consumer";
            safeCallback(callback, { error: message });
        }
    });

    socket.on("pause-consumer", async (data: unknown, callback: unknown) => {
        try {
            if (!data || typeof data !== "object") {
                return safeCallback(callback, { error: "Invalid payload" });
            }

            const { consumerId } = data as { consumerId?: string };
            if (!consumerId) {
                return safeCallback(callback, { error: "consumerId is required" });
            }

            const { roomId, peerId } = socket.data;
            const room = RouterManager.getRoom(roomId);
            const peer = room?.getPeer(peerId);
            const consumer = peer?.getConsumer(consumerId);

            if (!consumer) {
                return safeCallback(callback, { error: "Consumer not found" });
            }

            await consumer.pause();
            safeCallback(callback, { paused: true });
        } catch (error: unknown) {
            const message = error instanceof Error ? error.message : "Failed to pause consumer";
            safeCallback(callback, { error: message });
        }
    });
}
