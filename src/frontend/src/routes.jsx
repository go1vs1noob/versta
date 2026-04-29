import { Navigate, Route, Routes } from 'react-router-dom';
import { Layout } from './components/Layout';
import { OrderListPage } from './features/orders/OrderListPage';
import { CreateOrderPage } from './features/orders/CreateOrderPage';
import { OrderDetailsPage } from './features/orders/OrderDetailsPage';

const NotFound = () => (
    <Layout>
        <h1 className="text-xl font-medium text-slate-900">Страница не найдена</h1>
    </Layout>
);

export const AppRoutes = () => (
    <Routes>
        <Route path="/" element={<Navigate to="/orders" replace />} />
        <Route
            path="/orders"
            element={
                <Layout>
                    <OrderListPage />
                </Layout>
            }
        />
        <Route
            path="/orders/new"
            element={
                <Layout>
                    <CreateOrderPage />
                </Layout>
            }
        />
        <Route
            path="/orders/:number"
            element={
                <Layout>
                    <OrderDetailsPage />
                </Layout>
            }
        />
        <Route path="*" element={<NotFound />} />
    </Routes>
);
