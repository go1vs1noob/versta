import { AppRoutes } from './routes';
import { Toaster } from './components/Toaster';

export default function App() {
    return (
        <>
            <Toaster />
            <AppRoutes />
        </>
    );
}
