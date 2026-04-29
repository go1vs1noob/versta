export const Field = ({ label, error, children }) => {
    return (
        <div className="flex flex-col gap-1">
            {label ? <label className="text-sm font-medium text-slate-900">{label}</label> : null}
            {children}
            {error ? <span className="text-sm text-red-500">{error}</span> : null}
        </div>
    );
};
