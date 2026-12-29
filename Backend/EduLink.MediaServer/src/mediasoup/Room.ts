import { types as mediasoupTypes } from "mediasoup";
import { Peer } from "./Peer.js";

export class Room {
    public id: string;
    public router: mediasoupTypes.Router;
    private peers: Map<string, Peer>;

    constructor(id: string, router: mediasoupTypes.Router) {
        this.id = id;
        this.router = router;
        this.peers = new Map();
    }

    public addPeer(peer: Peer) {
        const existing = this.peers.get(peer.id);
        if (existing) {
            existing.close();
        }
        this.peers.set(peer.id, peer);
    }

    public getPeer(id: string): Peer | undefined {
        return this.peers.get(id);
    }

    public getPeers(): Peer[] {
        return Array.from(this.peers.values());
    }

    public removePeer(id: string) {
        const peer = this.peers.get(id);
        if (peer) {
            peer.close();
            this.peers.delete(id);
        }
    }

    public getPeerBySocketId(socketId: string): Peer | undefined {
        return Array.from(this.peers.values()).find((p) => p.socketId === socketId);
    }

    public getRouterRtpCapabilities() {
        return this.router.rtpCapabilities;
    }

    public getPeerList() {
        return Array.from(this.peers.keys());
    }

    public getExistingProducers(excludePeerId: string) {
        const producers: Array<{ producerId: string; peerId: string; kind: mediasoupTypes.MediaKind }> = [];
        this.peers.forEach((peer) => {
            if (peer.id === excludePeerId) return;
            peer.producers.forEach((producer) => {
                if (!producer.closed) {
                    producers.push({
                        producerId: producer.id,
                        peerId: peer.id,
                        kind: producer.kind
                    });
                }
            });
        });
        return producers;
    }
}
