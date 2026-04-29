import dayjs from 'dayjs';
import 'dayjs/locale/ru';

dayjs.locale('ru');

export const formatPickupDateLong = (iso) => dayjs(iso).format('D MMMM YYYY [г.]');
export const formatPickupDateNumeric = (iso) => dayjs(iso).format('DD.MM.YYYY');
export const formatPickupDateCompact = (date) => dayjs(date).format('DD.MM.YY');
