import React, { useMemo, useState } from "react";
import { Link, Outlet, useLocation, useNavigate } from "react-router-dom";
import {
  BookOpen,
  School,
  Award,
  User as UserIcon,
  ShieldAlert,
  LogOut,
  Menu,
  X,
  Home,
  Users,
  PlusCircle,
  KeyRound,
  LayoutDashboard,
  FileText,
  Bell,
  Send,
  Compass,
  type LucideIcon,
} from "lucide-react";
import useAuth from "../features/auth/hooks/useAuth";
import NotificationBell from "../features/notifications/components/NotificationBell";
import InstallPrompt from "./InstallPrompt";
import type { UserRole } from "../features/auth/types/auth.types";

interface NavItem {
  name: string;
  path: string;
  icon: LucideIcon;
  end?: boolean;
}

const ROLE_LABELS: Record<UserRole, string> = {
  admin: "Administrator",
  instructor: "Teacher",
  student: "Student",
};

const NAV_ITEMS_BY_ROLE: Record<UserRole, NavItem[]> = {
  admin: [
    { name: "Dashboard", path: "/admin", icon: LayoutDashboard, end: true },
    { name: "Moderation", path: "/admin/moderation", icon: ShieldAlert },
    { name: "Audit Logs", path: "/admin/audit-logs", icon: FileText },
    { name: "Send Alerts", path: "/notifications/send", icon: Send },
    { name: "Notifications", path: "/notifications", icon: Bell, end: true },
    { name: "My Profile", path: "/profile/me", icon: UserIcon },
  ],
  instructor: [
    { name: "Home", path: "/home", icon: Home },
    { name: "Explore", path: "/courses?tab=explore", icon: Compass },
    { name: "My Courses", path: "/courses?tab=my", icon: BookOpen },
    { name: "Create Course", path: "/courses/create", icon: PlusCircle },
    { name: "Classrooms", path: "/classrooms", icon: School },
    { name: "Community", path: "/community", icon: Users },
    { name: "Notifications", path: "/notifications", icon: Bell, end: true },
    { name: "My Profile", path: "/profile/me", icon: UserIcon },
  ],
  student: [
    { name: "Home", path: "/home", icon: Home },
    { name: "Explore", path: "/courses?tab=explore", icon: Compass },
    { name: "My Courses", path: "/courses?tab=enrolled", icon: BookOpen },
    { name: "Classrooms", path: "/classrooms", icon: School, end: true },
    { name: "Join Classroom", path: "/classrooms/join", icon: KeyRound },
    { name: "Community", path: "/community", icon: Users },
    { name: "Certificates", path: "/certificates", icon: Award },
    { name: "Notifications", path: "/notifications", icon: Bell, end: true },
    { name: "My Profile", path: "/profile/me", icon: UserIcon },
  ],
};

const getDefaultPathForRole = (role: UserRole) =>
  role === "admin" ? "/admin" : "/home";

const isPathAllowedForRole = (pathname: string, role: UserRole): boolean => {
  // Admin-only routes
  if (pathname.startsWith("/admin")) {
    return role === "admin";
  }

  // Teacher-only routes (creating/editing courses & assignments)
  if (
    pathname === "/courses/create" ||
    /^\/courses\/[^/]+\/edit(\/|$)/.test(pathname) ||
    /^\/classrooms\/[^/]+\/assignments\/create(\/|$)/.test(pathname) ||
    /^\/assignments\/[^/]+\/edit(\/|$)/.test(pathname)
  ) {
    return role === "instructor";
  }

  // Student-only routes (joining classrooms, certificates, course checkout)
  if (
    pathname === "/classrooms/join" ||
    pathname.startsWith("/certificates") ||
    pathname.startsWith("/checkout")
  ) {
    return role === "student";
  }

  // Admin & Teacher only (sending notifications)
  if (pathname === "/notifications/send") {
    return role === "admin" || role === "instructor";
  }

  return true;
};

export const Layout: React.FC = () => {
  const { user, isAuthenticated, isInitializing, logout } = useAuth();
  const location = useLocation();
  const navigate = useNavigate();
  const [isSidebarOpen, setIsSidebarOpen] = useState(false);

  const normalizedRole: UserRole = useMemo(() => {
    const raw = user?.role?.toLowerCase();
    if (raw === "admin" || raw === "instructor" || raw === "student") {
      return raw;
    }
    return "student";
  }, [user?.role]);

  React.useEffect(() => {
    if (!isInitializing) {
      if (!isAuthenticated || !user) {
        navigate("/login", { replace: true });
      } else if (!isPathAllowedForRole(location.pathname, normalizedRole)) {
        navigate(getDefaultPathForRole(normalizedRole), { replace: true });
      }
    }
  }, [isInitializing, isAuthenticated, user, normalizedRole, location.pathname, navigate]);

  const navItems = NAV_ITEMS_BY_ROLE[normalizedRole];
  const homePath = getDefaultPathForRole(normalizedRole);
  const roleLabel = ROLE_LABELS[normalizedRole];

  const mobileTabItems: NavItem[] = useMemo(() => {
    if (normalizedRole === "admin") {
      return [
        { name: "Home", path: "/admin", icon: LayoutDashboard, end: true },
        { name: "Moderate", path: "/admin/moderation", icon: ShieldAlert },
        { name: "Logs", path: "/admin/audit-logs", icon: FileText },
        { name: "Alerts", path: "/notifications", icon: Bell, end: true },
        { name: "Profile", path: "/profile/me", icon: UserIcon },
      ];
    }
    return [
      { name: "Home", path: "/home", icon: Home },
      { name: "Explore", path: "/courses?tab=explore", icon: Compass },
      { name: "Classes", path: "/classrooms", icon: School, end: true },
      { name: "Groups", path: "/community", icon: Users },
      { name: "Profile", path: "/profile/me", icon: UserIcon },
    ];
  }, [normalizedRole]);

  const isNavItemActive = (item: NavItem) => {
    if (item.path.includes("?")) {
      const [itemPath, itemQuery] = item.path.split("?");
      if (location.pathname !== itemPath) return false;
      const currentTab = new URLSearchParams(location.search).get("tab");
      const itemTab = new URLSearchParams(itemQuery).get("tab");
      if (itemTab === "explore" && !currentTab) return true;
      return currentTab === itemTab;
    }
    if (item.end) {
      return location.pathname === item.path;
    }
    return (
      location.pathname === item.path ||
      location.pathname.startsWith(`${item.path}/`)
    );
  };

  const handleLogout = async () => {
    await logout();
    navigate("/login");
  };

  const toggleSidebar = () => {
    setIsSidebarOpen(!isSidebarOpen);
  };

  if (isInitializing) {
    return (
      <div className="min-h-screen bg-gray-50 dark:bg-zinc-950 flex items-center justify-center">
        <div className="animate-spin rounded-full h-12 w-12 border-t-2 border-b-2 border-violet-600"></div>
      </div>
    );
  }

  if (!isAuthenticated || !user) {
    return null;
  }

  return (
    <div className="min-h-screen bg-gray-50 dark:bg-zinc-950 flex flex-col md:flex-row text-gray-900 dark:text-zinc-100 transition-colors duration-200">
      {/* Sidebar for desktop */}
      <aside className="hidden md:flex flex-col w-64 bg-white dark:bg-zinc-900 border-r border-gray-200 dark:border-zinc-800 shrink-0">
        <div className="h-16 flex items-center px-6 border-b border-gray-200 dark:border-zinc-800">
          <Link to={homePath} className="flex items-center gap-2.5">
            <img
              src="/edulink-mark.svg"
              alt="EduLink"
              className="h-8 w-8 shrink-0 dark:hidden"
            />
            <span className="font-black text-lg tracking-tight bg-gradient-to-r from-violet-600 to-indigo-500 bg-clip-text text-transparent dark:hidden">
              EduLink
            </span>
            <img
              src="/edulink-logo-horizontal-dark.svg"
              alt="EduLink"
              className="hidden h-8 w-auto dark:block"
            />
          </Link>
        </div>

        <nav className="flex-1 px-4 py-6 space-y-1">
          {navItems.map((item) => {
            const Icon = item.icon;
            const isActive = isNavItemActive(item);
            return (
              <Link
                key={item.name}
                to={item.path}
                className={`flex items-center gap-3 px-4 py-3 rounded-xl text-sm font-semibold transition-all duration-200 ${
                  isActive
                    ? "bg-violet-50 dark:bg-violet-950/30 text-violet-600 dark:text-violet-400"
                    : "text-gray-500 dark:text-zinc-400 hover:bg-gray-100 dark:hover:bg-zinc-800/50 hover:text-gray-900 dark:hover:text-white"
                }`}
              >
                <Icon size={18} />
                {item.name}
              </Link>
            );
          })}
        </nav>

        <div className="p-4 border-t border-gray-200 dark:border-zinc-800">
          {user && (
            <div className="flex items-center gap-3 px-3 py-2 rounded-xl mb-4">
              <div className="w-10 h-10 rounded-full bg-violet-100 dark:bg-violet-950/50 flex items-center justify-center text-violet-600 dark:text-violet-400 font-bold uppercase text-sm">
                {user?.name?.charAt(0) || "U"}
              </div>
              <div className="flex-1 min-w-0">
                <p className="text-sm font-semibold truncate text-gray-900 dark:text-white">
                  {user.name}
                </p>
                <p className="text-xs truncate text-gray-400 dark:text-zinc-500">
                  {roleLabel}
                </p>
              </div>
            </div>
          )}
          <button
            onClick={handleLogout}
            className="w-full flex items-center gap-3 px-4 py-3 rounded-xl text-sm font-semibold text-rose-600 dark:text-rose-400 hover:bg-rose-50 dark:hover:bg-rose-950/20 transition-all duration-200"
          >
            <LogOut size={18} />
            Logout
          </button>
        </div>
      </aside>

      {/* Native-Style Mobile Top App Bar (iOS & Android) */}
      <header className="md:hidden pt-[env(safe-area-inset-top)] bg-white/85 dark:bg-[#111520]/85 backdrop-blur-xl border-b border-gray-200/80 dark:border-zinc-800/80 sticky top-0 z-40">
        <div className="h-14 flex items-center justify-between px-3">
          <button
            type="button"
            onClick={toggleSidebar}
            aria-label="Open menu"
            className="w-10 h-10 flex items-center justify-center text-gray-600 dark:text-zinc-300 active:scale-95 hover:bg-gray-100/80 dark:hover:bg-zinc-800/80 rounded-full transition-all"
          >
            <Menu size={20} />
          </button>

          <Link to={homePath} className="flex items-center gap-2">
            <img
              src="/edulink-mark.svg"
              alt="EduLink"
              className="h-6 w-6 shrink-0 dark:hidden"
            />
            <span className="font-black text-[16px] tracking-tight bg-gradient-to-r from-violet-600 to-indigo-500 bg-clip-text text-transparent dark:hidden">
              EduLink
            </span>
            <img
              src="/edulink-logo-horizontal-dark.svg"
              alt="EduLink"
              className="hidden h-6 w-auto dark:block"
            />
          </Link>

          <div className="flex items-center gap-1">
            <NotificationBell />
          </div>
        </div>
      </header>

      {/* Mobile Drawer Sidebar */}
      {isSidebarOpen && (
        <div className="md:hidden fixed inset-0 z-50 flex">
          <div
            className="fixed inset-0 bg-black/45 backdrop-blur-xs"
            onClick={toggleSidebar}
          />
          <aside className="relative flex flex-col w-72 bg-white dark:bg-zinc-900 h-full p-4 border-r border-gray-200 dark:border-zinc-800">
            <div className="flex items-center justify-between pb-4 border-b border-gray-100 dark:border-zinc-800 mb-6">
              <span className="font-black text-lg bg-gradient-to-r from-violet-600 to-indigo-500 bg-clip-text text-transparent">
                EduLink Menu
              </span>
              <button
                onClick={toggleSidebar}
                className="p-2 text-gray-500 dark:text-zinc-400 hover:bg-gray-100 dark:hover:bg-zinc-800 rounded-lg"
              >
                <X size={20} />
              </button>
            </div>

            <nav className="flex-1 space-y-1">
              {navItems.map((item) => {
                const Icon = item.icon;
                const isActive = isNavItemActive(item);
                return (
                  <Link
                    key={item.name}
                    to={item.path}
                    onClick={toggleSidebar}
                    className={`flex items-center gap-3 px-4 py-3 rounded-xl text-sm font-semibold transition-all duration-200 ${
                      isActive
                        ? "bg-violet-50 dark:bg-violet-950/30 text-violet-600 dark:text-violet-400"
                        : "text-gray-500 dark:text-zinc-400 hover:bg-gray-100 dark:hover:bg-zinc-800/50 hover:text-gray-900 dark:hover:text-white"
                    }`}
                  >
                    <Icon size={18} />
                    {item.name}
                  </Link>
                );
              })}
            </nav>

            <div className="pt-4 border-t border-gray-150 dark:border-zinc-850">
              <button
                onClick={handleLogout}
                className="w-full flex items-center gap-3 px-4 py-3 rounded-xl text-sm font-semibold text-rose-600 dark:text-rose-400 hover:bg-rose-50 dark:hover:bg-rose-950/20 transition-all duration-200"
              >
                <LogOut size={18} />
                Logout
              </button>
            </div>
          </aside>
        </div>
      )}

      {/* Main Content Area */}
      <main className="flex-1 overflow-y-auto px-3 sm:px-4 md:px-8 pt-4 md:pt-6 pb-24 md:pb-8 max-w-full">
        <Outlet />
      </main>

      {/* PWA Install Banner (Android / iOS Safari) */}
      <InstallPrompt />

      {/* Native-Style Mobile Bottom Tab Bar (iOS & Android) */}
      <nav
        aria-label="Mobile navigation"
        className="md:hidden fixed bottom-0 inset-x-0 z-40 bg-white/90 dark:bg-[#111520]/90 backdrop-blur-xl border-t border-gray-200/80 dark:border-zinc-800/80 pb-[env(safe-area-inset-bottom)]"
      >
        <div className="grid grid-cols-5 h-16 max-w-lg mx-auto px-1">
          {mobileTabItems.map((item) => {
            const Icon = item.icon;
            const isActive = isNavItemActive(item);
            return (
              <Link
                key={item.name}
                to={item.path}
                className="flex flex-col items-center justify-center gap-0.5 active:scale-95 transition-transform"
              >
                <span
                  className={`flex items-center justify-center w-12 h-7 rounded-full transition-colors ${
                    isActive
                      ? "bg-[#eff6ff] dark:bg-[#1e3a5f]/70 text-[#1564bf] dark:text-[#60a5fa]"
                      : "text-gray-500 dark:text-zinc-400"
                  }`}
                >
                  <Icon size={20} strokeWidth={isActive ? 2.4 : 1.9} />
                </span>
                <span
                  className={`text-[10px] leading-none tracking-tight ${
                    isActive
                      ? "font-bold text-[#1564bf] dark:text-[#60a5fa]"
                      : "font-medium text-gray-500 dark:text-zinc-400"
                  }`}
                >
                  {item.name}
                </span>
              </Link>
            );
          })}
        </div>
      </nav>
    </div>
  );
};

export default Layout;
