import React from 'react';

interface PasswordStrengthProps {
  password?: string;
}

export const PasswordStrength: React.FC<PasswordStrengthProps> = ({ password = '' }) => {
  if (!password) return null;

  // Calculate score based on rules
  const getStrengthScore = (pass: string) => {
    let score = 0;
    if (pass.length >= 8) score++;
    if (/[A-Z]/.test(pass)) score++;
    if (/[0-9]/.test(pass)) score++;
    if (/[^A-Za-z0-9]/.test(pass)) score++;
    return score;
  };

  const score = getStrengthScore(password);

  const getStrengthData = (s: number) => {
    if (s <= 1) {
      return {
        label: 'Weak',
        bgClass: 'bg-red-500',
        textClass: 'text-red-500',
        bars: 1,
      };
    }
    if (s <= 3) {
      return {
        label: 'Medium',
        bgClass: 'bg-amber-500',
        textClass: 'text-amber-500',
        bars: 2,
      };
    }
    return {
      label: 'Strong',
      bgClass: 'bg-emerald-500',
      textClass: 'text-emerald-500',
      bars: 3,
    };
  };

  const { label, bgClass, textClass, bars } = getStrengthData(score);

  return (
    <div className="flex flex-col gap-1.5 mt-2">
      <div className="flex gap-1">
        <div className={`flex-1 h-1 rounded-sm bg-gray-200 transition-all duration-300 ${bars >= 1 ? bgClass : ''}`} />
        <div className={`flex-1 h-1 rounded-sm bg-gray-200 transition-all duration-300 ${bars >= 2 ? bgClass : ''}`} />
        <div className={`flex-1 h-1 rounded-sm bg-gray-200 transition-all duration-300 ${bars >= 3 ? bgClass : ''}`} />
      </div>
      <div className={`text-[10px] font-bold text-right uppercase tracking-wider mt-0.5 ${textClass}`}>
        Password Strength: {label}
      </div>
    </div>
  );
};

export default PasswordStrength;
