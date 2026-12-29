import type { RouteObject } from 'react-router-dom';
import InstitutionDashboardPage from './pages/InstitutionDashboardPage';

export const institutionRoutes: RouteObject[] = [
  {
    path: '/institutions',
    element: <InstitutionDashboardPage />,
  },
];

export default institutionRoutes;
