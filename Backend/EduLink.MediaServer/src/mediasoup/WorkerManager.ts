import * as mediasoup from "mediasoup";
import { types as mediasoupTypes } from "mediasoup";

export class WorkerManager {
    private static workers: mediasoupTypes.Worker[] = [];
    private static nextWorkerIndex = 0;

    private static async createWorker(rtcMinPort: number, rtcMaxPort: number): Promise<mediasoupTypes.Worker> {
        const worker = await mediasoup.createWorker({
            logLevel: "warn",
            logTags: ["info", "ice", "dtls", "rtp", "srtp", "rtcp"],
            rtcMinPort,
            rtcMaxPort
        });

        worker.on("died", async () => {
            console.error(`mediasoup worker died [pid:${worker.pid}]. Replacing worker...`);
            const index = this.workers.indexOf(worker);
            if (index !== -1) {
                this.workers.splice(index, 1);
            }
            try {
                const replacement = await this.createWorker(rtcMinPort, rtcMaxPort);
                this.workers.push(replacement);
                console.log(`Replaced dead worker with [pid:${replacement.pid}]`);
            } catch (err) {
                console.error("Failed to respawn mediasoup worker:", err);
            }
        });

        return worker;
    }

    public static async initialize(numWorkers: number): Promise<void> {
        const count = Math.max(1, numWorkers);
        const baseMinPort = Number(process.env.RTC_MIN_PORT) || 10000;
        const baseMaxPort = Number(process.env.RTC_MAX_PORT) || 10999;
        const totalPorts = Math.max(count * 100, baseMaxPort - baseMinPort + 1);
        const portsPerWorker = Math.floor(totalPorts / count);

        for (let i = 0; i < count; i++) {
            const rtcMinPort = baseMinPort + i * portsPerWorker;
            const rtcMaxPort = rtcMinPort + portsPerWorker - 1;
            const worker = await this.createWorker(rtcMinPort, rtcMaxPort);
            this.workers.push(worker);
        }
    }

    public static getWorkerCount(): number {
        return this.workers.length;
    }

    public static getNextWorker(): mediasoupTypes.Worker {
        if (this.workers.length === 0) {
            throw new Error("No mediasoup workers available");
        }
        const worker = this.workers[this.nextWorkerIndex % this.workers.length];
        if (!worker) {
            throw new Error("No mediasoup workers available");
        }
        this.nextWorkerIndex = (this.nextWorkerIndex + 1) % this.workers.length;
        return worker;
    }

    public static closeAll(): void {
        for (const worker of this.workers) {
            if (!worker.closed) {
                worker.close();
            }
        }
        this.workers = [];
    }
}
