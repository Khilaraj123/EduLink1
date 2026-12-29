import { Room } from "./Room.js";
import { WorkerManager } from "./WorkerManager.js";
import { mediaCodecs } from "./MediaCodec.js";

export class RouterManager {
    private static rooms: Map<string, Room> = new Map();
    private static pendingRooms: Map<string, Promise<Room>> = new Map();

    public static async getOrCreateRoom(roomId: string): Promise<Room> {
        const existing = this.rooms.get(roomId);
        if (existing) {
            return existing;
        }

        const pending = this.pendingRooms.get(roomId);
        if (pending) {
            return pending;
        }

        const creationPromise = (async () => {
            const worker = WorkerManager.getNextWorker();
            const router = await worker.createRouter({ mediaCodecs });
            const room = new Room(roomId, router);
            this.rooms.set(roomId, room);
            console.log(`Created room ${roomId} on worker [pid:${worker.pid}]`);
            return room;
        })();

        this.pendingRooms.set(roomId, creationPromise);

        try {
            return await creationPromise;
        } finally {
            this.pendingRooms.delete(roomId);
        }
    }

    public static getRoom(roomId: string): Room | undefined {
        return this.rooms.get(roomId);
    }

    public static removeRoom(roomId: string) {
        const room = this.rooms.get(roomId);
        if (room) {
            if (!room.router.closed) {
                room.router.close();
            }
            this.rooms.delete(roomId);
            console.log(`Removed room ${roomId}`);
        }
    }

    public static closeAll() {
        for (const roomId of Array.from(this.rooms.keys())) {
            this.removeRoom(roomId);
        }
    }
}
