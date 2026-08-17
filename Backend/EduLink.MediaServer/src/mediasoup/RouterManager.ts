import { Router } from "mediasoup/node/lib/types";
import { Room } from "./Room.js";
import { WorkerManager } from "./WorkerManager.js";
import { mediaCodecs } from "./MediaCodec.js";

export class RouterManager {
    private static rooms: Map<string, Room> = new Map();

    public static async getOrCreateRoom(roomId: string): Promise<Room> {
        let room = this.rooms.get(roomId);
        if (!room) {
            const worker = WorkerManager.getNextWorker();
            const router = await worker.createRouter({ mediaCodecs });
            room = new Room(roomId, router);
            this.rooms.set(roomId, room);
            console.log(`Created room ${roomId} on worker [pid:${worker.pid}]`);
        }
        return room;
    }

    public static getRoom(roomId: string): Room | undefined {
        return this.rooms.get(roomId);
    }

    public static removeRoom(roomId: string) {
        const room = this.rooms.get(roomId);
        if (room) {
            room.router.close();
            this.rooms.delete(roomId);
            console.log(`Removed room ${roomId}`);
        }
    }
}
