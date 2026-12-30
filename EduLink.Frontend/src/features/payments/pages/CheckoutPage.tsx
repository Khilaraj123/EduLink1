import React, { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { ArrowLeft, CreditCard, Wallet, ShieldCheck, Sparkles, Info, Loader2 } from 'lucide-react';
import { getCourseById } from '../../courses/api/courseApi';
import type { CourseDetail } from '../../courses/types/course.types';
import { completeDemoPayment } from '../api/paymentsApi';

export const CheckoutPage: React.FC = () => {
  const { courseId } = useParams<{ courseId: string }>();
  const navigate = useNavigate();
  const [course, setCourse] = useState<CourseDetail | null>(null);
  const [loading, setLoading] = useState(true);
  const [paymentMethod, setPaymentMethod] = useState<'stripe' | 'khalti' | 'esewa'>('stripe');
  const [demoAccount, setDemoAccount] = useState('4242 •••• •••• 4242');
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchCourse = async () => {
      if (!courseId) return;
      try {
        const data = await getCourseById(courseId);
        setCourse(data);
      } catch (err) {
        console.error(err);
        setError('Failed to fetch course details.');
      } finally {
        setLoading(false);
      }
    };
    fetchCourse();
  }, [courseId]);

  const handleMethodChange = (method: 'stripe' | 'khalti' | 'esewa') => {
    setPaymentMethod(method);
    if (method === 'stripe') setDemoAccount('4242 •••• •••• 4242');
    if (method === 'khalti') setDemoAccount('9800000000');
    if (method === 'esewa') setDemoAccount('9806800001');
  };

  const handlePayment = async () => {
    if (!courseId || !course) return;
    setSubmitting(true);
    setError(null);

    try {
      // Short simulated gateway delay for realistic demo experience
      await new Promise((resolve) => setTimeout(resolve, 600));
      const res = await completeDemoPayment({ courseId, method: paymentMethod });
      navigate(
        `/payment/success/${courseId}?gateway=${paymentMethod}&demo=1&paymentId=${encodeURIComponent(
          res.paymentId
        )}&transactionId=${encodeURIComponent(res.transactionId)}`
      );
    } catch (err: unknown) {
      const axiosErr = err as { response?: { data?: { message?: string } } };
      console.error(err);
      setError(axiosErr.response?.data?.message || 'Demo payment failed. Please try again.');
      setSubmitting(false);
    }
  };

  if (loading) {
    return (
      <div className="max-w-4xl mx-auto py-16 px-4 text-center">
        <div className="animate-spin rounded-full h-12 w-12 border-t-2 border-b-2 border-violet-600 mx-auto"></div>
        <p className="mt-4 text-gray-500 dark:text-zinc-400">Loading checkout summary...</p>
      </div>
    );
  }

  if (!course) {
    return (
      <div className="max-w-4xl mx-auto py-16 px-4 text-center">
        <p className="text-red-500 font-semibold">Course not found.</p>
        <button onClick={() => navigate('/courses')} className="mt-4 text-violet-600 hover:underline">
          Back to Courses
        </button>
      </div>
    );
  }

  return (
    <div className="max-w-4xl mx-auto py-8 px-4 text-left">
      <button
        onClick={() => navigate(`/courses/${courseId}`)}
        className="flex items-center gap-2 text-sm font-semibold text-violet-600 dark:text-violet-400 hover:underline mb-6 cursor-pointer"
      >
        <ArrowLeft size={16} />
        Back to Course
      </button>

      <div className="mb-6">
        <h1 className="!text-3xl !font-black tracking-tight !m-0">Checkout</h1>
        <div className="mt-3 flex items-start gap-2.5 rounded-xl border border-amber-200 dark:border-amber-900/50 bg-amber-50 dark:bg-amber-950/25 px-4 py-3 text-xs text-amber-800 dark:text-amber-200">
          <Info size={16} className="shrink-0 mt-0.5" />
          <p className="m-0">
            <strong>Demo Payment Mode (University Project):</strong> No real money is charged. Any selected payment method and demo input will succeed automatically and unlock the course.
          </p>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-5 gap-8">
        {/* Payment options */}
        <div className="lg:col-span-3 space-y-6">
          <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-2xl p-6 shadow-sm space-y-4">
            <h2 className="!text-lg !font-bold !m-0">Select Payment Method</h2>

            {error && (
              <div className="bg-rose-50 dark:bg-rose-950/20 border border-rose-200 dark:border-rose-800 text-rose-600 dark:text-rose-400 rounded-xl p-3 text-sm">
                {error}
              </div>
            )}

            <div className="space-y-3">
              {/* Stripe option */}
              <label
                className={`flex items-center justify-between p-4 border rounded-xl cursor-pointer transition-all duration-200 ${
                  paymentMethod === 'stripe'
                    ? 'border-violet-600 bg-violet-50/50 dark:bg-violet-950/10'
                    : 'border-gray-200 dark:border-zinc-800 hover:bg-gray-50 dark:hover:bg-zinc-800/50'
                }`}
              >
                <div className="flex items-center gap-3">
                  <input
                    type="radio"
                    name="payment"
                    checked={paymentMethod === 'stripe'}
                    onChange={() => handleMethodChange('stripe')}
                    className="text-violet-600 focus:ring-violet-500"
                  />
                  <div>
                    <span className="font-semibold block text-sm">Credit / Debit Card (Stripe Demo)</span>
                    <span className="text-xs text-gray-500 dark:text-zinc-400">Instant simulated card approval</span>
                  </div>
                </div>
                <CreditCard className="text-violet-600" size={24} />
              </label>

              {/* Khalti option */}
              <label
                className={`flex items-center justify-between p-4 border rounded-xl cursor-pointer transition-all duration-200 ${
                  paymentMethod === 'khalti'
                    ? 'border-violet-600 bg-violet-50/50 dark:bg-violet-950/10'
                    : 'border-gray-200 dark:border-zinc-800 hover:bg-gray-50 dark:hover:bg-zinc-800/50'
                }`}
              >
                <div className="flex items-center gap-3">
                  <input
                    type="radio"
                    name="payment"
                    checked={paymentMethod === 'khalti'}
                    onChange={() => handleMethodChange('khalti')}
                    className="text-violet-600 focus:ring-violet-500"
                  />
                  <div>
                    <span className="font-semibold block text-sm">Khalti Wallet (Demo)</span>
                    <span className="text-xs text-gray-500 dark:text-zinc-400">Instant simulated wallet approval</span>
                  </div>
                </div>
                <Wallet className="text-purple-600 font-bold" size={24} />
              </label>

              {/* eSewa option */}
              <label
                className={`flex items-center justify-between p-4 border rounded-xl cursor-pointer transition-all duration-200 ${
                  paymentMethod === 'esewa'
                    ? 'border-violet-600 bg-violet-50/50 dark:bg-violet-950/10'
                    : 'border-gray-200 dark:border-zinc-800 hover:bg-gray-50 dark:hover:bg-zinc-800/50'
                }`}
              >
                <div className="flex items-center gap-3">
                  <input
                    type="radio"
                    name="payment"
                    checked={paymentMethod === 'esewa'}
                    onChange={() => handleMethodChange('esewa')}
                    className="text-violet-600 focus:ring-violet-500"
                  />
                  <div>
                    <span className="font-semibold block text-sm">eSewa Mobile Wallet (Demo)</span>
                    <span className="text-xs text-gray-500 dark:text-zinc-400">Instant simulated eSewa approval</span>
                  </div>
                </div>
                <span className="font-extrabold text-green-600 text-lg">eSewa</span>
              </label>
            </div>

            <div className="pt-2 space-y-1.5">
              <label
                htmlFor="demo-payment-id"
                className="block text-xs font-semibold text-gray-500 dark:text-zinc-400"
              >
                {paymentMethod === 'stripe'
                  ? 'Demo Card Number (any value works)'
                  : paymentMethod === 'khalti'
                    ? 'Demo Khalti ID / Phone (any value works)'
                    : 'Demo eSewa ID / Phone (any value works)'}
              </label>
              <input
                id="demo-payment-id"
                type="text"
                value={demoAccount}
                onChange={(e) => setDemoAccount(e.target.value)}
                className="w-full h-10 px-3 rounded-lg border border-gray-300 dark:border-zinc-700 bg-white dark:bg-zinc-800 text-sm text-gray-900 dark:text-white focus:outline-none focus:ring-2 focus:ring-violet-500/20 focus:border-violet-500"
              />
            </div>
          </div>
        </div>

        {/* Course Billing Summary */}
        <div className="lg:col-span-2 space-y-6">
          <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-2xl p-6 shadow-sm sticky top-6">
            <h2 className="!text-lg !font-bold !m-0 mb-4">Order Summary</h2>

            <div className="flex gap-3 pb-4 border-b border-gray-100 dark:border-zinc-800 mb-4">
              <div className="w-16 h-12 bg-gray-100 dark:bg-zinc-800 rounded-lg shrink-0 flex items-center justify-center text-zinc-500">
                <Sparkles size={20} className="text-violet-600" />
              </div>
              <div className="min-w-0">
                <h3 className="font-bold text-sm truncate text-gray-900 dark:text-white">{course.title}</h3>
                <p className="text-xs text-gray-500 dark:text-zinc-400 truncate">
                  by {course.instructorName || 'Instructor'}
                </p>
              </div>
            </div>

            <div className="space-y-2.5 text-sm mb-6">
              <div className="flex justify-between">
                <span className="text-gray-500">Original Price</span>
                <span className="font-semibold">${course.price}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-gray-500">VAT/Taxes</span>
                <span className="font-semibold">$0.00</span>
              </div>
              <div className="flex justify-between border-t border-gray-100 dark:border-zinc-800 pt-3 text-base font-black">
                <span>Total</span>
                <span>${course.price}</span>
              </div>
            </div>

            <button
              onClick={handlePayment}
              disabled={submitting}
              className="w-full inline-flex items-center justify-center gap-2 bg-violet-600 hover:bg-violet-700 text-white font-bold py-3 rounded-xl shadow-md shadow-violet-600/10 hover:shadow-violet-600/20 transition-all duration-150 disabled:opacity-60 cursor-pointer"
            >
              {submitting ? (
                <>
                  <Loader2 size={16} className="animate-spin" />
                  Processing Demo Payment...
                </>
              ) : (
                `Pay $${course.price} (Demo)`
              )}
            </button>

            <div className="flex items-center justify-center gap-1.5 mt-4 text-xs text-gray-400">
              <ShieldCheck size={14} className="text-emerald-500" />
              <span>University Demo Checkout — Always Succeeds</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default CheckoutPage;
