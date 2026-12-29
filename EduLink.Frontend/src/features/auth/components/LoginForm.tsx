import React, { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useNavigate } from 'react-router-dom';
import { Eye, EyeOff, Loader2 } from 'lucide-react';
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
    <div className="w-full bg-[#ffffff] rounded-2xl p-8 border border-[#e6e8ec] shadow-[0_1px_2px_rgba(0,0,0,0.03)] text-left">
      <div className="mb-6">
        <h1 className="!text-[22px] !font-semibold !tracking-[-0.02em] !m-0 text-[#111827] leading-snug">
          Sign in
        </h1>
        <p className="text-sm text-[#6b7280] mt-1.5 leading-relaxed">
          Enter your credentials to access your account.
        </p>
      </div>

      {/* Login Form */}
      <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
        {/* Email Field */}
        <div>
          <label
            className="block text-[13px] font-medium text-[#374151] mb-1.5"
            htmlFor="login-email"
          >
            Email
          </label>
          <input
            id="login-email"
            type="email"
            autoComplete="email"
            placeholder="name@university.edu"
            className={`w-full h-10 px-3 rounded-lg border bg-[#ffffff] text-sm text-[#111827] placeholder-[#9ca3af] outline-none transition-colors ${
              errors.email
                ? 'border-[#ef4444] focus:border-[#ef4444] focus:ring-2 focus:ring-[#ef4444]/15'
                : 'border-[#e2e5ea] hover:border-[#cfd4dc] focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12'
            }`}
            {...register('email')}
            disabled={isSubmitting}
          />
          {errors.email && (
            <p className="text-[#dc2626] text-xs mt-1.5">{errors.email.message}</p>
          )}
        </div>

        {/* Password Field */}
        <div>
          <div className="flex justify-between items-center mb-1.5">
            <label
              className="block text-[13px] font-medium text-[#374151]"
              htmlFor="login-password"
            >
              Password
            </label>
            <a
              className="text-[13px] text-[#6b7280] hover:text-[#1564bf] transition-colors cursor-pointer"
              href="#forgot-password"
              onClick={(e) => {
                e.preventDefault();
                navigate('/forgot-password');
              }}
            >
              Forgot password?
            </a>
          </div>
          <div className="relative">
            <input
              id="login-password"
              type={showPassword ? 'text' : 'password'}
              autoComplete="current-password"
              placeholder="Enter your password"
              className={`w-full h-10 pl-3 pr-10 rounded-lg border bg-[#ffffff] text-sm text-[#111827] placeholder-[#9ca3af] outline-none transition-colors ${
                errors.password
                  ? 'border-[#ef4444] focus:border-[#ef4444] focus:ring-2 focus:ring-[#ef4444]/15'
                  : 'border-[#e2e5ea] hover:border-[#cfd4dc] focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12'
              }`}
              {...register('password')}
              disabled={isSubmitting}
            />
            <button
              type="button"
              className="absolute right-3 top-1/2 -translate-y-1/2 text-[#9ca3af] hover:text-[#4b5563] transition-colors cursor-pointer"
              onClick={() => setShowPassword(!showPassword)}
              aria-label={showPassword ? 'Hide password' : 'Show password'}
              disabled={isSubmitting}
            >
              {showPassword ? <EyeOff size={16} /> : <Eye size={16} />}
            </button>
          </div>
          {errors.password && (
            <p className="text-[#dc2626] text-xs mt-1.5">{errors.password.message}</p>
          )}
        </div>

        {/* Remember me */}
        <div className="flex items-center gap-2 pt-0.5">
          <input
            id="remember"
            type="checkbox"
            className="w-4 h-4 rounded border-[#d1d5db] accent-[#1564bf] cursor-pointer"
          />
          <label
            className="text-[13px] text-[#6b7280] select-none cursor-pointer hover:text-[#374151] transition-colors"
            htmlFor="remember"
          >
            Remember me
          </label>
        </div>

        {/* Server Error Message */}
        {serverError && (
          <div
            role="alert"
            className="rounded-lg border border-[#fecaca] bg-[#fef2f2] px-3 py-2.5 text-[13px] text-[#b91c1c]"
          >
            {serverError}
          </div>
        )}

        {/* Submit Button */}
        <button
          type="submit"
          className="w-full h-10 bg-[#1564bf] hover:bg-[#1153a1] active:bg-[#0d47a1] text-[#ffffff] font-medium text-sm rounded-lg transition-colors flex items-center justify-center gap-2 cursor-pointer disabled:opacity-60 disabled:cursor-not-allowed mt-1"
          disabled={isSubmitting}
        >
          {isSubmitting ? (
            <>
              <Loader2 className="animate-spin" size={16} />
              Signing in...
            </>
          ) : (
            'Sign in'
          )}
        </button>
      </form>

      {/* Divider */}
      <div className="flex items-center gap-3 my-6">
        <div className="flex-1 h-px bg-[#eceef2]" />
        <span className="text-xs text-[#9ca3af] select-none">or</span>
        <div className="flex-1 h-px bg-[#eceef2]" />
      </div>

      {/* Social Login */}
      <div className="grid grid-cols-2 gap-3">
        <button
          type="button"
          onClick={() => console.log('Google login clicked')}
          className="flex items-center justify-center gap-2 h-10 border border-[#e2e5ea] rounded-lg bg-[#ffffff] hover:bg-[#f9fafb] hover:border-[#cfd4dc] transition-colors cursor-pointer font-medium text-[#374151] text-[13px]"
        >
          <svg className="w-4 h-4 shrink-0" viewBox="0 0 24 24" aria-hidden="true">
            <path
              fill="#4285F4"
              d="M22.56 12.25c0-.78-.07-1.53-.2-2.25H12v4.26h5.92c-.26 1.37-1.04 2.53-2.21 3.31v2.77h3.57c2.08-1.92 3.28-4.74 3.28-8.09z"
            />
            <path
              fill="#34A853"
              d="M12 23c2.97 0 5.46-.98 7.28-2.66l-3.57-2.77c-.98.66-2.23 1.06-3.71 1.06-2.86 0-5.29-1.93-6.16-4.53H2.18v2.84C3.99 20.53 7.7 23 12 23z"
            />
            <path
              fill="#FBBC05"
              d="M5.84 14.09c-.22-.66-.35-1.36-.35-2.09s.13-1.43.35-2.09V7.07H2.18C1.43 8.55 1 10.22 1 12s.43 3.45 1.18 4.93l2.85-2.22.81-.62z"
            />
            <path
              fill="#EA4335"
              d="M12 5.38c1.62 0 3.06.56 4.21 1.64l3.15-3.15C17.45 2.09 14.97 1 12 1 7.7 1 3.99 3.47 2.18 7.07l3.66 2.84c.87-2.6 3.3-4.53 6.16-4.53z"
            />
          </svg>
          <span>Google</span>
        </button>
        <button
          type="button"
          onClick={() => console.log('Microsoft login clicked')}
          className="flex items-center justify-center gap-2 h-10 border border-[#e2e5ea] rounded-lg bg-[#ffffff] hover:bg-[#f9fafb] hover:border-[#cfd4dc] transition-colors cursor-pointer font-medium text-[#374151] text-[13px]"
        >
          <svg className="w-4 h-4 shrink-0" viewBox="0 0 21 21" aria-hidden="true">
            <rect x="1" y="1" width="9" height="9" fill="#F25022" />
            <rect x="11" y="1" width="9" height="9" fill="#7FBA00" />
            <rect x="1" y="11" width="9" height="9" fill="#00A4EF" />
            <rect x="11" y="11" width="9" height="9" fill="#FFB900" />
          </svg>
          <span>Microsoft</span>
        </button>
      </div>

      {/* Signup Redirection Option */}
      <p className="mt-6 text-center text-[13px] text-[#6b7280]">
        Don't have an account?{' '}
        <a
          className="text-[#1564bf] font-medium hover:underline cursor-pointer"
          href="#register"
          onClick={(e) => {
            e.preventDefault();
            onRegisterLinkClick?.();
          }}
        >
          Sign up
        </a>
      </p>
    </div>
  );
};

export default LoginForm;