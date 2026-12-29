import { Server, Socket } from "socket.io";
import jwt, { JwtPayload as StdJwtPayload, VerifyOptions } from "jsonwebtoken";
import { registerRoomHandlers } from "./room.socket.js";
import { registerProducerHandlers } from "./producer.socket.js";
import { registerConsumerHandlers } from "./consumer.socket.js";
import { RouterManager } from "../mediasoup/RouterManager.js";

const CLAIM_NAME_ID = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier";
const CLAIM_EMAIL = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress";
const CLAIM_ROLE = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";

export function cleanupSocketRoom(socket: Socket) {
    const roomId = socket.data.roomId as string | undefined;
    const peerId = socket.data.peerId as string | undefined;
    if (!roomId || !peerId) {
        return;
    }

    const room = RouterManager.getRoom(roomId);
    if (room) {
        room.removePeer(peerId);
        socket.to(roomId).emit("peer-disconnected", { peerId });

        if (room.getPeers().length === 0) {
            RouterManager.removeRoom(roomId);
        }
    }

    socket.leave(roomId);
    socket.data.roomId = undefined;
    socket.data.peerId = undefined;
}

export function registerSocketHandlers(io: Server) {
    io.use((socket, next) => {
        const token = socket.handshake.auth?.token;
        if (typeof token !== "string" || !token.trim()) {
            return next(new Error("Authentication error: Token missing"));
        }

        const secret = process.env.JWT_SECRET;
        if (!secret) {
            console.error("FATAL: JWT_SECRET environment variable is not configured.");
            return next(new Error("Authentication error: Server misconfigured"));
        }

        try {
            const verifyOptions: VerifyOptions = {
                algorithms: ["HS256"]
            };
            if (process.env.JWT_ISSUER) {
                verifyOptions.issuer = process.env.JWT_ISSUER;
            }
            if (process.env.JWT_AUDIENCE) {
                verifyOptions.audience = process.env.JWT_AUDIENCE;
            }

            const decoded = jwt.verify(token, secret, verifyOptions) as StdJwtPayload & Record<string, unknown>;
            const userId = String(decoded.nameid ?? decoded.sub ?? decoded[CLAIM_NAME_ID] ?? "");
            if (!userId) {
                return next(new Error("Authentication error: Missing user identifier claim"));
            }

            const email = String(decoded.email ?? decoded[CLAIM_EMAIL] ?? "");
            const rawRole = decoded.role ?? decoded[CLAIM_ROLE];
            const role = Array.isArray(rawRole) ? String(rawRole[0] ?? "") : String(rawRole ?? "");

            socket.data.token = token;
            socket.data.user = { id: userId, email, role };
            next();
        } catch {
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
            cleanupSocketRoom(socket);
        });
    });
}
