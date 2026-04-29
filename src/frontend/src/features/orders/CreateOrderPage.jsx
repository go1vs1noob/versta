import { Link } from 'react-router-dom';
import { CreateOrderForm } from './CreateOrderForm';

export const CreateOrderPage = () => {
    return (
        <div className="space-y-6">
            <Link
                to="/orders"
                className="inline-flex items-center gap-1 text-sm text-slate-500 hover:text-slate-900"
            >
                ← К списку заказов
            </Link>
            <CreateOrderForm />
        </div>
    );
};
