import React, { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { Eye, EyeOff, Loader2, UserPlus, GraduationCap, School } from 'lucide-react';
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
    <div className="w-full bg-white rounded-2xl p-8 md:p-10 shadow-[0_8px_30px_rgb(0,0,0,0.04)] border border-gray-150 hover:shadow-[0_20px_40px_rgb(0,0,0,0.08)] transition-all duration-300 relative z-10">
      <div className="flex flex-col items-center mb-6">
        <h2 className="text-2xl text-gray-900 font-bold mb-1.5 tracking-tight">Create Account</h2>
        <p className="text-sm text-gray-400">
          Already have an account?{' '}
          <a
            href="#login"
            className="text-violet-600 font-extrabold hover:underline transition-all cursor-pointer"
            onClick={(e) => { e.preventDefault(); onLoginLinkClick?.(); }}
          >
            Sign in
          </a>
        </p>
      </div>

      <form className="space-y-4 text-left" onSubmit={handleSubmit(onSubmit)}>
        {/* Full Name */}
        <div className="space-y-1.5">
          <label className="block text-xs font-bold text-gray-700 uppercase tracking-wide" htmlFor="register-name">Full Name</label>
          <div className="relative">
            <input
              id="register-name"
              type="text"
              placeholder="John Doe"
              className={`w-full h-12 px-4 rounded-xl border ${errors.name ? 'border-red-500 focus:border-red-500 focus:ring-red-500/10' : 'border-gray-250 focus:border-violet-600 focus:ring-violet-600/10'
                } focus:ring-4 bg-white text-sm text-gray-900 outline-none transition-all duration-250 placeholder-gray-400`}
              {...register('name')}
              disabled={isSubmitting}
            />
          </div>
          {errors.name && (
            <p className="text-red-500 text-xs mt-1.5 ml-1 font-semibold">{errors.name.message}</p>
          )}
        </div>

        {/* Email Address */}
        <div className="space-y-1.5">
          <label className="block text-xs font-bold text-gray-700 uppercase tracking-wide" htmlFor="register-email">Email Address</label>
          <div className="relative">
            <input
              id="register-email"
              type="email"
              placeholder="name@example.com"
              className={`w-full h-12 px-4 rounded-xl border ${errors.email ? 'border-red-500 focus:border-red-500 focus:ring-red-500/10' : 'border-gray-250 focus:border-violet-600 focus:ring-violet-600/10'
                } focus:ring-4 bg-white text-sm text-gray-900 outline-none transition-all duration-250 placeholder-gray-400`}
              {...register('email')}
              disabled={isSubmitting}
            />
          </div>
          {errors.email && (
            <p className="text-red-500 text-xs mt-1.5 ml-1 font-semibold">{errors.email.message}</p>
          )}
        </div>

        {/* Role Selector (Student vs Instructor Toggle) */}
        <div className="space-y-1.5">
          <label className="block text-xs font-bold text-gray-700 uppercase tracking-wide">I want to join as a</label>
          <div className="grid grid-cols-2 gap-2 bg-gray-50 border border-gray-200 rounded-xl p-1">
            <button
              type="button"
              className={`flex items-center justify-center gap-2 py-2.5 rounded-lg text-xs font-bold transition-all duration-250 cursor-pointer ${selectedRole === 'student'
                  ? 'bg-white text-violet-600 shadow-sm border border-gray-150'
                  : 'text-gray-500 hover:text-gray-700'
                }`}
              onClick={() => setValue('role', 'student')}
              disabled={isSubmitting}
            >
              <GraduationCap size={16} />
              Student
            </button>
            <button
              type="button"
              className={`flex items-center justify-center gap-2 py-2.5 rounded-lg text-xs font-bold transition-all duration-250 cursor-pointer ${selectedRole === 'instructor'
                  ? 'bg-white text-violet-600 shadow-sm border border-gray-150'
                  : 'text-gray-500 hover:text-gray-700'
                }`}
              onClick={() => setValue('role', 'instructor')}
              disabled={isSubmitting}
            >
              <School size={16} />
              Instructor
            </button>
          </div>
          {errors.role && (
            <p className="text-red-500 text-xs mt-1.5 ml-1 font-semibold">{errors.role.message}</p>
          )}
        </div>

        {/* Password */}
        <div className="space-y-1.5">
          <label className="block text-xs font-bold text-gray-700 uppercase tracking-wide" htmlFor="register-password">Password</label>
          <div className="relative">
            <input
              id="register-password"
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
          {/* Password Strength Indicator */}
          <PasswordStrength password={passwordVal} />
        </div>

        {/* Confirm Password */}
        <div className="space-y-1.5">
          <label className="block text-xs font-bold text-gray-700 uppercase tracking-wide" htmlFor="register-confirmPassword">Confirm Password</label>
          <div className="relative">
            <input
              id="register-confirmPassword"
              type={showConfirmPassword ? 'text' : 'password'}
              placeholder="••••••••"
              className={`w-full h-12 pl-4 pr-12 rounded-xl border ${errors.confirmPassword ? 'border-red-500 focus:border-red-500 focus:ring-red-500/10' : 'border-gray-250 focus:border-violet-600 focus:ring-violet-600/10'
                } focus:ring-4 bg-white text-sm text-gray-900 outline-none transition-all duration-250 placeholder-gray-400`}
              {...register('confirmPassword')}
              disabled={isSubmitting}
            />
            <button
              type="button"
              className="absolute right-3.5 top-1/2 -translate-y-1/2 text-gray-450 hover:text-gray-700 transition-colors cursor-pointer"
              onClick={() => setShowConfirmPassword(!showConfirmPassword)}
              title={showConfirmPassword ? 'Hide password' : 'Show password'}
              disabled={isSubmitting}
            >
              {showConfirmPassword ? <EyeOff size={18} /> : <Eye size={18} />}
            </button>
          </div>
          {errors.confirmPassword && (
            <p className="text-red-500 text-xs mt-1.5 ml-1 font-semibold">{errors.confirmPassword.message}</p>
          )}
        </div>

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
              Creating account...
            </>
          ) : (
            <>
              <UserPlus size={18} />
              Sign Up
            </>
          )}
        </button>
      </form>
    </div>
  );
};

export default RegisterForm;
