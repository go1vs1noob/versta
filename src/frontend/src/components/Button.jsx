const variants = {
    primary: 'bg-slate-900 text-white hover:bg-slate-800',
    secondary: 'bg-white text-slate-900 border border-slate-300 hover:bg-slate-100'
};

export const Button = ({ variant = 'primary', type = 'button', className = '', children, ...rest }) => {
    const variantClasses = variants[variant] ?? variants.primary;
    return (
        <button
            type={type}
            className={`inline-flex items-center justify-center rounded-md px-4 py-2 text-sm font-medium transition disabled:opacity-50 disabled:pointer-events-none ${variantClasses} ${className}`}
            {...rest}
        >
            {children}
        </button>
    );
};
