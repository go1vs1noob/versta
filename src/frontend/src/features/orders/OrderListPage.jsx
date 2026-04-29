import { useEffect, useMemo, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { toast } from 'sonner';
import dayjs from 'dayjs';
import { Button } from '../../components/Button';
import { Spinner } from '../../components/Spinner';
import { useOrders } from '../../hooks/useOrders';
import { useDebouncedValue } from '../../lib/useDebouncedValue';
import { DEFAULT_PAGE_SIZE } from '../../lib/constants';
import { formatPickupDateNumeric } from '../../lib/format';
import { OrderListFilters } from './OrderListFilters';
import { OrderListPagination } from './OrderListPagination';

const EMPTY_FILTERS = {
    number: '',
    senderCity: '',
    receiverCity: '',
    weightFrom: '',
    weightTo: '',
    pickupRange: null
};

const buildQueryParams = (filters, page, pageSize) => {
    const params = { page, pageSize };
    if (filters.number) {
        params.number = filters.number;
    }
    if (filters.senderCity) {
        params.senderCity = filters.senderCity;
    }
    if (filters.receiverCity) {
        params.receiverCity = filters.receiverCity;
    }
    const weightFrom = filters.weightFrom.replace(',', '.');
    if (weightFrom !== '' && !Number.isNaN(Number(weightFrom))) {
        params.weightFrom = Number(weightFrom);
    }
    const weightTo = filters.weightTo.replace(',', '.');
    if (weightTo !== '' && !Number.isNaN(Number(weightTo))) {
        params.weightTo = Number(weightTo);
    }
    if (filters.pickupRange?.from) {
        params.pickupDateFrom = dayjs(filters.pickupRange.from).format('YYYY-MM-DD');
    }
    if (filters.pickupRange?.to) {
        params.pickupDateTo = dayjs(filters.pickupRange.to).format('YYYY-MM-DD');
    }
    return params;
};

const formatWeight = (kg) => `${Number(kg).toFixed(2)} кг`;

export const OrderListPage = () => {
    const [filters, setFilters] = useState(EMPTY_FILTERS);
    const [page, setPage] = useState(1);
    const [pageSize, setPageSize] = useState(DEFAULT_PAGE_SIZE);
    const navigate = useNavigate();

    const debouncedFilters = useDebouncedValue(filters, 300);

    const queryParams = useMemo(
        () => buildQueryParams(debouncedFilters, page, pageSize),
        [debouncedFilters, page, pageSize]
    );

    const { data, error, isLoading, isFetching } = useOrders(queryParams);

    useEffect(() => {
        if (!error) {
            return;
        }
        if (error.kind === 'validation') {
            const messages = Object.values(error.fieldErrors ?? {}).flat();
            toast.error(messages[0] ?? 'Некорректные параметры фильтра');
            return;
        }
        toast.error(error.message ?? 'Не удалось загрузить заказы');
    }, [error]);

    const handleFiltersChange = (next) => {
        setFilters(next);
        setPage(1);
    };

    const items = data?.items ?? [];
    const total = data?.total ?? 0;

    return (
        <div className="space-y-4">
            <div className="flex items-center justify-between">
                <h1 className="text-2xl font-semibold text-slate-900">Заказы</h1>
                <Button onClick={() => navigate('/orders/new')}>+ Новый заказ</Button>
            </div>

            <div className="overflow-hidden rounded-lg border border-slate-200 bg-white">
                <div className="relative">
                    {isFetching && !isLoading ? (
                        <div className="pointer-events-none absolute inset-0 z-10 flex items-start justify-end bg-white/40 p-3">
                            <Spinner />
                        </div>
                    ) : null}
                    <table className="w-full text-left text-sm">
                        <thead className="bg-white text-slate-500">
                            <tr>
                                <th className="px-4 py-3 font-medium">Номер</th>
                                <th className="px-4 py-3 font-medium">Город отправителя</th>
                                <th className="px-4 py-3 font-medium">Город получателя</th>
                                <th className="px-4 py-3 font-medium">Вес</th>
                                <th className="px-4 py-3 font-medium">Дата забора</th>
                            </tr>
                            <OrderListFilters filters={filters} onChange={handleFiltersChange} />
                        </thead>
                        <tbody>
                            {isLoading ? (
                                <tr>
                                    <td colSpan={5} className="px-4 py-12 text-center text-slate-500">
                                        <Spinner className="mr-2" />
                                        Загружаем заказы…
                                    </td>
                                </tr>
                            ) : items.length === 0 ? (
                                <tr>
                                    <td colSpan={5} className="px-4 py-12 text-center text-slate-500">
                                        Заказы не найдены
                                    </td>
                                </tr>
                            ) : (
                                items.map((order) => (
                                    <tr
                                        key={order.number}
                                        onClick={() => navigate(`/orders/${order.number}`)}
                                        className="cursor-pointer border-t border-slate-100 hover:bg-slate-50"
                                    >
                                        <td className="px-4 py-3 font-medium text-slate-900">
                                            <Link
                                                to={`/orders/${order.number}`}
                                                onClick={(e) => e.stopPropagation()}
                                                className="text-slate-900 underline-offset-4 hover:underline"
                                            >
                                                {order.number}
                                            </Link>
                                        </td>
                                        <td className="px-4 py-3 text-slate-700">{order.senderCity}</td>
                                        <td className="px-4 py-3 text-slate-700">{order.receiverCity}</td>
                                        <td className="px-4 py-3 tabular-nums text-slate-700">
                                            {formatWeight(order.weightKg)}
                                        </td>
                                        <td className="px-4 py-3 text-slate-700">{formatPickupDateNumeric(order.pickupDate)}</td>
                                    </tr>
                                ))
                            )}
                        </tbody>
                    </table>
                </div>
                <OrderListPagination
                    page={page}
                    pageSize={pageSize}
                    total={total}
                    itemsCount={items.length}
                    onPageChange={setPage}
                    onPageSizeChange={(value) => {
                        setPageSize(value);
                        setPage(1);
                    }}
                />
            </div>
        </div>
    );
};
