import { Server, Socket } from "socket.io";
import jwt from "jsonwebtoken";
import { registerRoomHandlers } from "./room.socket.js";
import { registerProducerHandlers } from "./producer.socket.js";
import { registerConsumerHandlers } from "./consumer.socket.js";
import { Peer } from "../mediasoup/Peer.js";
import { RouterManager } from "../mediasoup/RouterManager.js";

interface JwtPayload {
    nameid: string; // userId in .NET Identity
    email: string;
    role: string;
}

export function registerSocketHandlers(io: Server) {
    io.use((socket, next) => {
        const token = socket.handshake.auth.token;
        if (!token) {
            return next(new Error("Authentication error: Token missing"));
        }

        try {
            const secret = process.env.JWT_SECRET || "default_secret";
            const decoded = jwt.verify(token, secret) as JwtPayload;
            // Attach user data to socket
            socket.data.user = {
                id: decoded.nameid,
                email: decoded.email,
                role: decoded.role
            };
            next();
        } catch (err) {
            next(new Error("Authentication error: Invalid token"));
        }
    });

    io.on("connection", (socket: Socket) => {
        console.log(`Socket connected: ${socket.id}, User: ${socket.data.user.id}`);

        registerRoomHandlers(io, socket);
        registerProducerHandlers(io, socket);
        registerConsumerHandlers(io, socket);

        socket.on("disconnect", () => {
            console.log(`Socket disconnected: ${socket.id}`);
            // Cleanup logic (remove peer from room)
            if (socket.data.roomId && socket.data.peerId) {
                const room = RouterManager.getRoom(socket.data.roomId);
                if (room) {
                    room.removePeer(socket.data.peerId);
                    socket.to(socket.data.roomId).emit("peer-disconnected", { peerId: socket.data.peerId });

                    if (room.getPeers().length === 0) {
                        RouterManager.removeRoom(socket.data.roomId);
                    }
                }
            }
        });
    });
}
