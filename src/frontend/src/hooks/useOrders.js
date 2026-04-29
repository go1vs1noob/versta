import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { getOrders } from '../api/orders';

export const useOrders = (filters) =>
    useQuery({
        queryKey: ['orders', filters],
        queryFn: () => getOrders(filters),
        placeholderData: keepPreviousData
    });
