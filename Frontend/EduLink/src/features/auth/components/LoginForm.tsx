import React, { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useNavigate } from 'react-router-dom';
import { Eye, EyeOff, Loader2, LogIn } from 'lucide-react';
import { loginSchema, type LoginInput } from '../schemas/loginSchema';
import { useAuth } from '../hooks/useAuth';
import { useAuthStore } from '../store/authStore';

interface LoginFormProps {
  onSuccess?: (user: any) => void;
  onRegisterLinkClick?: () => void;
}

export const LoginForm: React.FC<LoginFormProps> = ({ onSuccess, onRegisterLinkClick }) => {
  const [showPassword, setShowPassword] = useState(false);
  const [serverError, setServerError] = useState<string | null>(null);
  const { login } = useAuth();
  const navigate = useNavigate();

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<LoginInput>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      email: '',
      password: '',
    },
  });

  const onSubmit = async (data: LoginInput) => {
    setServerError(null);
    try {
      const response = await login(data);
      console.log("Raw Login Response:", response);

      const userData = response?.user;
      const storeUser = useAuthStore.getState().user;
      const finalUser = userData || storeUser;

      if (onSuccess && finalUser) {
        onSuccess(finalUser);
      }

      const userRole = finalUser?.role?.toLowerCase();
      if (userRole === 'admin') {
        navigate('/admin');
      } else {
        navigate('/home');
      }
    } catch (err: any) {
      console.error('Catch block caught login error:', err);
      const msg = err.response?.data?.message || err.message || 'Invalid email or password. Please try again.';
      setServerError(msg);
    }
  };

  return (
    <div className="w-full bg-white rounded-2xl p-8 md:p-10 shadow-[0_8px_30px_rgb(0,0,0,0.04)] border border-gray-150 hover:shadow-[0_20px_40px_rgb(0,0,0,0.08)] transition-all duration-300 relative z-10">
      <div className="flex flex-col items-center mb-6">
        <div className="mb-3">
          <span className="text-3xl font-black text-violet-600 tracking-tight select-none">
            EduLink
          </span>
        </div>
        <h2 className="text-2xl text-gray-900 mb-1.5 font-bold tracking-tight">Welcome Back</h2>
        <p className="text-sm text-gray-400 text-center leading-relaxed">
          Login to your educational portal to continue your learning journey.
        </p>
      </div>

      {/* Social Login Cluster */}
      <div className="grid grid-cols-2 gap-3.5 mb-6">
        <button
          type="button"
          onClick={() => console.log('Google login clicked')}
          className="flex items-center justify-center gap-2 py-2.5 border border-gray-250 rounded-xl hover:bg-gray-50 hover:border-gray-350 transition-all duration-200 cursor-pointer font-semibold text-gray-700 text-sm"
        >
          <span className="select-none">Google</span>
        </button>
        <button
          type="button"
          onClick={() => console.log('Microsoft login clicked')}
          className="flex items-center justify-center gap-2 py-2.5 border border-gray-250 rounded-xl hover:bg-gray-50 hover:border-gray-350 transition-all duration-200 cursor-pointer font-semibold text-gray-700 text-sm"
        >
          <span className="select-none">Microsoft</span>
        </button>
      </div>

      <div className="flex items-center gap-3 mb-6 text-gray-400">
        <div className="flex-grow h-[1px] bg-gray-150"></div>
        <span className="text-[10px] uppercase tracking-widest text-gray-400 font-bold select-none">
          or continue with email
        </span>
        <div className="flex-grow h-[1px] bg-gray-150"></div>
      </div>

      {/* Login Form */}
      <form onSubmit={handleSubmit(onSubmit)} className="space-y-4 text-left">
        {/* Email Field */}
        <div>
          <label className="block text-xs font-bold text-gray-700 mb-2 uppercase tracking-wide" htmlFor="login-email">
            Email Address
          </label>
          <input
            id="login-email"
            type="email"
            placeholder="name@university.edu"
            className={`w-full h-12 px-4 rounded-xl border ${errors.email ? 'border-red-500 focus:border-red-500 focus:ring-red-500/10' : 'border-gray-250 focus:border-violet-600 focus:ring-violet-600/10'
              } focus:ring-4 bg-white text-sm text-gray-900 outline-none transition-all duration-250 placeholder-gray-400`}
            {...register('email')}
            disabled={isSubmitting}
          />
          {errors.email && (
            <p className="text-red-500 text-xs mt-1.5 ml-1 font-semibold">{errors.email.message}</p>
          )}
        </div>

        {/* Password Field */}
        <div>
          <div className="flex justify-between items-center mb-2">
            <label className="block text-xs font-bold text-gray-700 uppercase tracking-wide" htmlFor="login-password">
              Password
            </label>
            <a
              className="text-xs text-violet-600 hover:underline transition-all cursor-pointer font-bold"
              href="#forgot-password"
              onClick={(e) => { e.preventDefault(); navigate('/forgot-password'); }}
            >
              Forgot Password?
            </a>
          </div>
          <div className="relative">
            <input
              id="login-password"
              type={showPassword ? 'text' : 'password'}
              placeholder="••••••••"
              className={`w-full h-12 pl-4 pr-12 rounded-xl border ${errors.password ? 'border-red-500 focus:border-red-500 focus:ring-red-500/10' : 'border-gray-250 focus:border-violet-600 focus:ring-violet-600/10'
                } focus:ring-4 bg-white text-sm text-gray-900 outline-none transition-all duration-250 placeholder-gray-400`}
              {...register('password')}
              disabled={isSubmitting}
            />
            <button
              type="button"
              className="absolute right-3.5 top-1/2 -translate-y-1/2 text-gray-450 hover:text-gray-700 transition-colors cursor-pointer"
              onClick={() => setShowPassword(!showPassword)}
              title={showPassword ? 'Hide password' : 'Show password'}
              disabled={isSubmitting}
            >
              {showPassword ? <EyeOff size={18} /> : <Eye size={18} />}
            </button>
          </div>
          {errors.password && (
            <p className="text-red-500 text-xs mt-1.5 ml-1 font-semibold">{errors.password.message}</p>
          )}
        </div>

        {/* Remember me */}
        <div className="flex items-center gap-2.5 ml-0.5 pb-1">
          <input
            id="remember"
            type="checkbox"
            className="w-4.5 h-4.5 rounded border-gray-300 text-violet-600 focus:ring-violet-600/20 cursor-pointer"
          />
          <label className="text-xs font-semibold text-gray-500 select-none cursor-pointer hover:text-gray-700 transition-colors" htmlFor="remember">
            Remember me for 30 days
          </label>
        </div>

        {/* Server Error Message */}
        {serverError && (
          <p className="text-red-500 text-xs text-center font-semibold mt-2">
            {serverError}
          </p>
        )}

        {/* Submit Button */}
        <button
          type="submit"
          className="w-full h-12 bg-violet-600 hover:bg-violet-750 text-white font-bold text-sm rounded-xl shadow-md hover:shadow-violet-600/10 hover:translate-y-[-1px] active:translate-y-[0px] transition-all duration-200 flex items-center justify-center gap-2 cursor-pointer disabled:opacity-50 disabled:cursor-not-allowed"
          disabled={isSubmitting}
        >
          {isSubmitting ? (
            <>
              <Loader2 className="animate-spin" size={18} />
              Signing in...
            </>
          ) : (
            <>
              Login
              <LogIn size={18} />
            </>
          )}
        </button>
      </form>

      {/* Signup Redirection Option */}
      <div className="mt-6 text-center">
        <p className="text-sm text-gray-400">
          Don't have an account?{' '}
          <a
            className="text-violet-600 font-extrabold hover:underline transition-all cursor-pointer"
            href="#register"
            onClick={(e) => {
              e.preventDefault();
              onRegisterLinkClick?.();
            }}
          >
            Sign Up
          </a>
        </p>
      </div>
    </div>
  );
};

export default LoginForm;