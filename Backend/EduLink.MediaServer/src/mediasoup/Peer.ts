import { types as mediasoupTypes } from "mediasoup";

export class Peer {
    public id: string;
    public userId: string;
    public socketId: string;
    public transports: Map<string, mediasoupTypes.WebRtcTransport>;
    public consumers: Map<string, mediasoupTypes.Consumer>;
    public producers: Map<string, mediasoupTypes.Producer>;
    public connectedTransports: Set<string>;

    constructor(id: string, userId: string, socketId: string) {
        this.id = id;
        this.userId = userId;
        this.socketId = socketId;
        this.transports = new Map();
        this.consumers = new Map();
        this.producers = new Map();
        this.connectedTransports = new Set();
    }

    public addTransport(transport: mediasoupTypes.WebRtcTransport) {
        this.transports.set(transport.id, transport);
    }

    public getTransport(id: string): mediasoupTypes.WebRtcTransport | undefined {
        return this.transports.get(id);
    }

    public addProducer(producer: mediasoupTypes.Producer) {
        this.producers.set(producer.id, producer);
    }

    public getProducer(id: string): mediasoupTypes.Producer | undefined {
        return this.producers.get(id);
    }

    public addConsumer(consumer: mediasoupTypes.Consumer) {
        this.consumers.set(consumer.id, consumer);
    }

    public getConsumer(id: string): mediasoupTypes.Consumer | undefined {
        return this.consumers.get(id);
    }

    public close() {
        this.transports.forEach((transport) => transport.close());
        this.transports.clear();
        this.producers.clear();
        this.consumers.clear();
        this.connectedTransports.clear();
    }
}
