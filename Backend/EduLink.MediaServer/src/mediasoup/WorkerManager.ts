import * as mediasoup from "mediasoup";
import { types as mediasoupTypes } from "mediasoup";

export class WorkerManager {
    private static workers: mediasoupTypes.Worker[] = [];
    private static nextWorkerIndex = 0;

    public static async initialize(numWorkers: number): Promise<void> {
        for (let i = 0; i < numWorkers; i++) {
            const worker = await mediasoup.createWorker({
                logLevel: "warn",
                logTags: [
                    "info",
                    "ice",
                    "dtls",
                    "rtp",
                    "srtp",
                    "rtcp"
                ],
                rtcMinPort: 10000,
                rtcMaxPort: 10100
            });

            worker.on("died", () => {
                console.error(`mediasoup worker died, exiting in 2 seconds... [pid:${worker.pid}]`);
                setTimeout(() => process.exit(1), 2000);
            });

            this.workers.push(worker);
        }
    }

    public static getWorkerCount(): number {
        return this.workers.length;
    }

    public static getNextWorker(): mediasoupTypes.Worker {
        const worker = this.workers[this.nextWorkerIndex];
        if (!worker) {
            throw new Error("No mediasoup workers available");
        }
        this.nextWorkerIndex = (this.nextWorkerIndex + 1) % this.workers.length;
        return worker;
    }
}
