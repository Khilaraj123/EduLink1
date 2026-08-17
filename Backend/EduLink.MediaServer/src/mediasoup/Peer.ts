import { Consumer, Producer, WebRtcTransport } from "mediasoup/node/lib/types";

export class Peer {
    public id: string;
    public userId: string;
    public socketId: string;
    public transports: Map<string, WebRtcTransport>;
    public consumers: Map<string, Consumer>;
    public producers: Map<string, Producer>;

    constructor(id: string, userId: string, socketId: string) {
        this.id = id;
        this.userId = userId;
        this.socketId = socketId;
        this.transports = new Map();
        this.consumers = new Map();
        this.producers = new Map();
    }

    public addTransport(transport: WebRtcTransport) {
        this.transports.set(transport.id, transport);
    }

    public getTransport(id: string): WebRtcTransport | undefined {
        return this.transports.get(id);
    }

    public addProducer(producer: Producer) {
        this.producers.set(producer.id, producer);
    }

    public getProducer(id: string): Producer | undefined {
        return this.producers.get(id);
    }

    public addConsumer(consumer: Consumer) {
        this.consumers.set(consumer.id, consumer);
    }

    public getConsumer(id: string): Consumer | undefined {
        return this.consumers.get(id);
    }

    public close() {
        this.transports.forEach((transport) => transport.close());
        this.producers.forEach((producer) => producer.close());
        this.consumers.forEach((consumer) => consumer.close());
        this.transports.clear();
        this.producers.clear();
        this.consumers.clear();
    }
}
