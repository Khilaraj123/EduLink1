import dotenv from "dotenv";
dotenv.config();

import http from "http";
import os from "os";

import express from "express";
import cors from "cors";
import helmet from "helmet";

import { Server } from "socket.io";

import { WorkerManager } from "./mediasoup/WorkerManager.js";

const app = express();

// Middleware
app.use(cors());
app.use(helmet());
app.use(express.json());

// Health Check
app.get("/health", (_, res) => {
    res.status(200).json({
        status: "ok",
        workers: WorkerManager.getWorkerCount(),
        uptime: process.uptime()
    });
});

// HTTP Server
const httpServer = http.createServer(app);

import { registerSocketHandlers } from "./sockets/connection.js";

// Socket.IO
export const io = new Server(httpServer, {
    cors: {
        origin: "*",
        methods: ["GET", "POST"]
    }
});

// Register Socket Handlers
registerSocketHandlers(io);

const PORT = Number(process.env.PORT) || 5000;

async function bootstrap() {
    try {
        console.log("================================");
        console.log("Starting EduLink Media Server...");
        console.log("================================");

        // Create mediasoup workers
        await WorkerManager.initialize(os.cpus().length);

        console.log(
            `Created ${WorkerManager.getWorkerCount()} mediasoup workers`
        );

        httpServer.listen(PORT, () => {
            console.log("--------------------------------");
            console.log(`Server running on port ${PORT}`);
            console.log("--------------------------------");
        });

    } catch (error) {
        console.error("Failed to start Media Server");
        console.error(error);

        process.exit(1);
    }
}

bootstrap();