import React, { useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { LoginForm } from '../components/LoginForm';

export const LoginPage: React.FC = () => {
  const navigate = useNavigate();

  useEffect(() => {
    document.title = 'Login - EduLink';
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
    <div className="bg-slate-50 min-h-screen flex flex-col overflow-x-hidden w-full text-gray-900 transition-colors duration-200">
      {/* TopNavBar */}
      <header className="w-full bg-white border-b border-gray-200 shadow-[0_1px_3px_rgb(0,0,0,0.02)] z-50">
        <div className="flex justify-between items-center px-6 md:px-8 py-4 max-w-7xl mx-auto transition-all duration-200 ease-in-out">
          <div
            className="text-2xl font-black text-violet-600 hover:text-violet-750 cursor-pointer select-none transition-colors"
            onClick={() => navigate('/home')}
          >
            EduLink
          </div>
          <nav className="hidden md:flex items-center gap-8">
            <a
              className="text-sm font-semibold text-gray-500 hover:text-violet-600 transition-colors"
              href="#courses"
              onClick={(e) => { e.preventDefault(); navigate('/courses'); }}
            >
              Courses
            </a>
            <a
              className="text-sm font-semibold text-gray-500 hover:text-violet-600 transition-colors"
              href="#instructors"
              onClick={(e) => e.preventDefault()}
            >
              Instructors
            </a>
            <a
              className="text-sm font-semibold text-gray-500 hover:text-violet-600 transition-colors"
              href="#pricing"
              onClick={(e) => e.preventDefault()}
            >
              Pricing
            </a>
          </nav>
          <div className="flex items-center gap-4">
            <button
              className="text-sm font-semibold text-gray-500 hover:text-violet-600 transition-colors px-4 py-2 cursor-pointer"
              onClick={() => navigate('/login')}
            >
              Login
            </button>
            <button
              className="bg-violet-600 hover:bg-violet-750 text-white font-semibold text-sm px-5 py-2.5 rounded-xl shadow-sm hover:translate-y-[-1px] active:translate-y-[0px] transition-all cursor-pointer"
              onClick={() => navigate('/register')}
            >
              Sign Up
            </button>
          </div>
        </div>
      </header>

      {/* Main Content Canvas */}
      <main className="flex-grow flex items-center justify-center px-4 py-12 md:py-16 relative overflow-hidden">
        {/* Subtle Ambient Background Decor */}
        <div className="absolute top-0 left-0 w-full h-full pointer-events-none opacity-50">
          <div className="absolute -top-[10%] -left-[10%] w-[40%] h-[40%] bg-violet-100/50 blur-[100px] rounded-full"></div>
          <div className="absolute -bottom-[10%] -right-[10%] w-[30%] h-[30%] bg-indigo-100/50 blur-[100px] rounded-full"></div>
        </div>

        {/* Content wrapper for split layout */}
        <div className="relative z-10 w-full max-w-7xl mx-auto flex flex-col lg:flex-row items-center justify-between gap-12">
          {/* Brand Presentation Illustration */}
          <div className="hidden lg:flex w-1/2 flex-col items-start justify-center pr-8 select-none">
            <span className="text-xs font-bold text-violet-600 uppercase tracking-widest mb-3">
              Empowering Education
            </span>
            <h1 className="text-4xl font-extrabold text-gray-900 tracking-tight leading-tight mb-4 text-left">
              The smartest way to learn, collaborate, and grow.
            </h1>
            <p className="text-base text-gray-500 max-w-md leading-relaxed text-left mb-8">
              Access classrooms, collaborate with peers, complete assignments, and earn verified certificates from top instructors.
            </p>
            <img 
              src="/auth_illustration.png" 
              alt="EduLink Learning Illustration" 
              className="w-full max-w-[380px] h-auto object-contain select-none opacity-90 hover:opacity-100 transition-opacity duration-300"
            />
          </div>

          {/* Login Form Wrapper */}
          <div className="w-full max-w-[440px] flex justify-center lg:justify-end shrink-0">
            <LoginForm
              onSuccess={handleSuccess}
              onRegisterLinkClick={handleRegisterClick}
            />
          </div>
        </div>
      </main>

      {/* Footer */}
      <footer className="w-full bg-white border-t border-gray-150">
        <div className="flex flex-col md:flex-row justify-between items-center px-6 md:px-8 py-6 max-w-7xl mx-auto w-full">
          <div className="flex flex-col gap-1 mb-4 md:mb-0 text-left">
            <div className="text-xl text-violet-600 font-extrabold">EduLink</div>
            <p className="text-xs font-semibold text-gray-400">© 2026 EduLink Inc. All rights reserved.</p>
          </div>
          <nav className="flex flex-wrap justify-center gap-x-6 gap-y-2">
            <a className="text-xs font-semibold text-gray-400 hover:text-violet-600 transition-colors" href="#terms" onClick={(e) => e.preventDefault()}>Terms of Service</a>
            <a className="text-xs font-semibold text-gray-400 hover:text-violet-600 transition-colors" href="#privacy" onClick={(e) => e.preventDefault()}>Privacy Policy</a>
            <a className="text-xs font-semibold text-gray-400 hover:text-violet-600 transition-colors" href="#help" onClick={(e) => e.preventDefault()}>Help Center</a>
            <a className="text-xs font-semibold text-gray-400 hover:text-violet-600 transition-colors" href="#contact" onClick={(e) => e.preventDefault()}>Contact Us</a>
          </nav>
        </div>
      </footer>
    </div>
  );
};

export default LoginPage;
