import type { RouteObject } from 'react-router-dom';
import LiveSessionsPage from './pages/LiveSessionsPage';
import LiveRoomPage from './pages/LiveRoomPage';

export const liveRoutes: RouteObject[] = [
  {
    path: '/classrooms/:classroomId/live',
    element: <LiveSessionsPage />,
  },
  {
    path: '/live/:sessionId',
    element: <LiveRoomPage />,
  },
];

export default liveRoutes;
