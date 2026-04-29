import { useEffect } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { toast } from 'sonner';
import { Spinner } from '../../components/Spinner';
import { useOrder } from '../../hooks/useOrder';
import { formatPickupDateLong } from '../../lib/format';

const Row = ({ label, value }) => (
    <div className="grid grid-cols-1 gap-1 border-t border-slate-200 px-6 py-4 first:border-t-0 sm:grid-cols-[260px_1fr] sm:gap-6">
        <div className="text-slate-500">{label}</div>
        <div className="text-slate-900">{value}</div>
    </div>
);

export const OrderDetailsPage = () => {
    const { number } = useParams();
    const navigate = useNavigate();
    const { data, error, isLoading } = useOrder(number);

    useEffect(() => {
        if (error?.kind === 'not_found') {
            toast.error('Заказ не найден');
            navigate('/orders', { replace: true });
            return;
        }
        if (error && error.kind !== 'not_found') {
            toast.error(error.message ?? 'Не удалось загрузить заказ');
        }
    }, [error, navigate]);

    return (
        <div className="space-y-6">
            <Link
                to="/orders"
                className="inline-flex items-center gap-1 text-sm text-slate-500 hover:text-slate-900"
            >
                ← К списку заказов
            </Link>

            {isLoading ? (
                <div className="flex items-center gap-3 text-slate-500">
                    <Spinner />
                    Загружаем заказ…
                </div>
            ) : data ? (
                <>
                    <div className="space-y-1">
                        <h1 className="text-2xl font-semibold text-slate-900 sm:text-3xl">{data.number}</h1>
                        <p className="text-sm text-slate-500">Заказ на доставку</p>
                    </div>

                    <div className="overflow-hidden rounded-lg border border-slate-200 bg-white">
                        <Row label="Город отправителя" value={data.senderCity} />
                        <Row label="Адрес отправителя" value={data.senderAddress} />
                        <Row label="Город получателя" value={data.receiverCity} />
                        <Row label="Адрес получателя" value={data.receiverAddress} />
                        <Row label="Вес груза" value={`${Number(data.weightKg).toFixed(2)} кг`} />
                        <Row label="Дата забора" value={formatPickupDateLong(data.pickupDate)} />
                    </div>
                </>
            ) : null}
        </div>
    );
};
