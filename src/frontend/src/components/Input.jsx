import { forwardRef } from 'react';

export const Input = forwardRef(({ className = '', error = false, ...rest }, ref) => {
    const borderClass = error ? 'border-red-400 focus:ring-red-300' : 'border-slate-300 focus:ring-slate-300';
    return (
        <input
            ref={ref}
            className={`w-full rounded-md border bg-white px-3 py-2 text-sm text-slate-900 placeholder-slate-400 focus:outline-none focus:ring-2 ${borderClass} ${className}`}
            {...rest}
        />
    );
});
