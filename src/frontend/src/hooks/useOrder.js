import { useQuery } from '@tanstack/react-query';
import { getOrderByNumber } from '../api/orders';

export const useOrder = (number) =>
    useQuery({
        queryKey: ['orders', number],
        queryFn: () => getOrderByNumber(number),
        retry: false,
        enabled: Boolean(number)
    });
