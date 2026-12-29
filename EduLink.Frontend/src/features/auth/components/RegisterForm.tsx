import React, { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { Eye, EyeOff, Loader2, GraduationCap, School } from 'lucide-react';
import { registerSchema, type RegisterInput } from '../schemas/registerSchema';
import { useAuth } from '../hooks/useAuth';
import { PasswordStrength } from './PasswordStrength';

interface RegisterFormProps {
  onSuccess?: (user: any) => void;
  onLoginLinkClick?: () => void;
}

export const RegisterForm: React.FC<RegisterFormProps> = ({ onSuccess, onLoginLinkClick }) => {
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [serverError, setServerError] = useState<string | null>(null);
  const { register: registerUser } = useAuth();

  const {
    register,
    handleSubmit,
    watch,
    setValue,
    formState: { errors, isSubmitting },
  } = useForm<RegisterInput>({
    resolver: zodResolver(registerSchema),
    defaultValues: {
      name: '',
      email: '',
      role: 'student',
      password: '',
      confirmPassword: '',
    },
  });

  const selectedRole = watch('role');
  const passwordVal = watch('password');

  const onSubmit = async (data: RegisterInput) => {
    setServerError(null);
    try {
      const response = await registerUser({
        name: data.name,
        email: data.email,
        password: data.password,
        role: data.role,
      });

      if (onSuccess) {
        onSuccess(response.user);
      }
    } catch (err: any) {
      const msg = err.response?.data?.message || 'Registration failed. Please check your inputs and try again.';
      setServerError(msg);
    }
  };

  return (
    <div className="w-full bg-[#ffffff] rounded-2xl p-8 border border-[#e6e8ec] shadow-[0_1px_2px_rgba(0,0,0,0.03)] text-left">
      <div className="mb-6">
        <h1 className="!text-[22px] !font-semibold !tracking-[-0.02em] !m-0 text-[#111827] leading-snug">
          Create account
        </h1>
        <p className="text-sm text-[#6b7280] mt-1.5 leading-relaxed">
          Enter your details to get started with EduLink.
        </p>
      </div>

      {/* Register Form */}
      <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
        {/* Full Name */}
        <div>
          <label
            className="block text-[13px] font-medium text-[#374151] mb-1.5"
            htmlFor="register-name"
          >
            Full name
          </label>
          <input
            id="register-name"
            type="text"
            autoComplete="name"
            placeholder="John Doe"
            className={`w-full h-10 px-3 rounded-lg border bg-[#ffffff] text-sm text-[#111827] placeholder-[#9ca3af] outline-none transition-colors ${
              errors.name
                ? 'border-[#ef4444] focus:border-[#ef4444] focus:ring-2 focus:ring-[#ef4444]/15'
                : 'border-[#e2e5ea] hover:border-[#cfd4dc] focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12'
            }`}
            {...register('name')}
            disabled={isSubmitting}
          />
          {errors.name && (
            <p className="text-[#dc2626] text-xs mt-1.5">{errors.name.message}</p>
          )}
        </div>

        {/* Email Field */}
        <div>
          <label
            className="block text-[13px] font-medium text-[#374151] mb-1.5"
            htmlFor="register-email"
          >
            Email
          </label>
          <input
            id="register-email"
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

        {/* Role Selector */}
        <div>
          <label className="block text-[13px] font-medium text-[#374151] mb-1.5">
            I am joining as
          </label>
          <div className="grid grid-cols-2 gap-1.5 bg-[#f3f4f6] border border-[#e5e7eb] rounded-lg p-1">
            <button
              type="button"
              className={`flex items-center justify-center gap-1.5 h-8 rounded-md text-[13px] font-medium transition-colors cursor-pointer ${
                selectedRole === 'student'
                  ? 'bg-[#ffffff] text-[#1564bf] shadow-[0_1px_2px_rgba(0,0,0,0.05)]'
                  : 'text-[#6b7280] hover:text-[#374151]'
              }`}
              onClick={() => setValue('role', 'student')}
              disabled={isSubmitting}
            >
              <GraduationCap size={15} />
              Student
            </button>
            <button
              type="button"
              className={`flex items-center justify-center gap-1.5 h-8 rounded-md text-[13px] font-medium transition-colors cursor-pointer ${
                selectedRole === 'instructor'
                  ? 'bg-[#ffffff] text-[#1564bf] shadow-[0_1px_2px_rgba(0,0,0,0.05)]'
                  : 'text-[#6b7280] hover:text-[#374151]'
              }`}
              onClick={() => setValue('role', 'instructor')}
              disabled={isSubmitting}
            >
              <School size={15} />
              Instructor
            </button>
          </div>
          {errors.role && (
            <p className="text-[#dc2626] text-xs mt-1.5">{errors.role.message}</p>
          )}
        </div>

        {/* Password Field */}
        <div>
          <label
            className="block text-[13px] font-medium text-[#374151] mb-1.5"
            htmlFor="register-password"
          >
            Password
          </label>
          <div className="relative">
            <input
              id="register-password"
              type={showPassword ? 'text' : 'password'}
              autoComplete="new-password"
              placeholder="Create a password"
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
          <PasswordStrength password={passwordVal} />
        </div>

        {/* Confirm Password Field */}
        <div>
          <label
            className="block text-[13px] font-medium text-[#374151] mb-1.5"
            htmlFor="register-confirmPassword"
          >
            Confirm password
          </label>
          <div className="relative">
            <input
              id="register-confirmPassword"
              type={showConfirmPassword ? 'text' : 'password'}
              autoComplete="new-password"
              placeholder="Re-enter your password"
              className={`w-full h-10 pl-3 pr-10 rounded-lg border bg-[#ffffff] text-sm text-[#111827] placeholder-[#9ca3af] outline-none transition-colors ${
                errors.confirmPassword
                  ? 'border-[#ef4444] focus:border-[#ef4444] focus:ring-2 focus:ring-[#ef4444]/15'
                  : 'border-[#e2e5ea] hover:border-[#cfd4dc] focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12'
              }`}
              {...register('confirmPassword')}
              disabled={isSubmitting}
            />
            <button
              type="button"
              className="absolute right-3 top-1/2 -translate-y-1/2 text-[#9ca3af] hover:text-[#4b5563] transition-colors cursor-pointer"
              onClick={() => setShowConfirmPassword(!showConfirmPassword)}
              aria-label={showConfirmPassword ? 'Hide password' : 'Show password'}
              disabled={isSubmitting}
            >
              {showConfirmPassword ? <EyeOff size={16} /> : <Eye size={16} />}
            </button>
          </div>
          {errors.confirmPassword && (
            <p className="text-[#dc2626] text-xs mt-1.5">{errors.confirmPassword.message}</p>
          )}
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
              Creating account...
            </>
          ) : (
            'Create account'
          )}
        </button>
      </form>

      {/* Sign-in Redirection Option */}
      <p className="mt-6 text-center text-[13px] text-[#6b7280]">
        Already have an account?{' '}
        <a
          className="text-[#1564bf] font-medium hover:underline cursor-pointer"
          href="#login"
          onClick={(e) => {
            e.preventDefault();
            onLoginLinkClick?.();
          }}
        >
          Sign in
        </a>
      </p>
    </div>
  );
};

export default RegisterForm;
