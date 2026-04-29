export const Layout = ({ children }) => {
    return (
        <div className="min-h-screen bg-slate-50">
            <main className="mx-auto max-w-6xl px-6 py-8">{children}</main>
        </div>
    );
};
