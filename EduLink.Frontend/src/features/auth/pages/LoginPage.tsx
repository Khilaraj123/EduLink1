import React, { useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { LoginForm } from '../components/LoginForm';

export const LoginPage: React.FC = () => {
  const navigate = useNavigate();

  useEffect(() => {
    document.title = 'Sign in - EduLink';
  }, []);

  const handleSuccess = (user: any) => {
    if (user.role === 'admin') {
      navigate('/admin');
    } else {
      navigate('/home');
    }
  };

  const handleRegisterClick = () => {
    navigate('/register');
  };

  return (
    <div className="fixed inset-0 overflow-y-auto bg-[#fafafa] text-[#111827] flex flex-col">
      <main className="flex-1 flex flex-col items-center justify-center px-5 py-12">
        <div className="w-full max-w-[400px] flex flex-col items-center">
          {/* Minimal Brand Mark */}
          <button
            type="button"
            onClick={() => navigate('/home')}
            className="inline-flex items-center gap-2.5 mb-8 group cursor-pointer focus:outline-none"
            aria-label="EduLink Home"
          >
            <img
              src="/edulink-app-icon.svg"
              alt="EduLink"
              className="h-8 w-8 rounded-lg"
            />
            <span className="text-[19px] font-semibold tracking-[-0.025em] text-[#111827]">
              EduLink
            </span>
          </button>

          {/* Centered Auth Card */}
          <LoginForm
            onSuccess={handleSuccess}
            onRegisterLinkClick={handleRegisterClick}
          />

          {/* Quiet Footer Links */}
          <footer className="mt-8 flex items-center gap-3 text-xs text-[#9ca3af]">
            <span>© 2026 EduLink</span>
            <span aria-hidden="true">·</span>
            <a
              href="#terms"
              onClick={(e) => e.preventDefault()}
              className="hover:text-[#4b5563] transition-colors"
            >
              Terms
            </a>
            <span aria-hidden="true">·</span>
            <a
              href="#privacy"
              onClick={(e) => e.preventDefault()}
              className="hover:text-[#4b5563] transition-colors"
            >
              Privacy
            </a>
          </footer>
        </div>
      </main>
    </div>
  );
};

export default LoginPage;
