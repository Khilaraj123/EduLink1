import { Router } from "mediasoup/node/lib/types";
import { Peer } from "./Peer.js";

export class Room {
    public id: string;
    public router: Router;
    private peers: Map<string, Peer>;

    constructor(id: string, router: Router) {
        this.id = id;
        this.router = router;
        this.peers = new Map();
    }

    public addPeer(peer: Peer) {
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

    public broadcast(socket: any, event: string, data: any) {
        // Broadcasst to everyone else in the room
        socket.to(this.id).emit(event, data);
    }

    public getRouterRtpCapabilities() {
        return this.router.rtpCapabilities;
    }

    public getPeerList() {
        return Array.from(this.peers.keys());
    }
}
