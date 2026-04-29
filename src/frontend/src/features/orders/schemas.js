import { z } from 'zod';
import dayjs from 'dayjs';
import { WEIGHT_FINAL_PATTERN } from '../../lib/validation';

const trimmedString = (max, requiredMessage, maxMessage) =>
    z
        .string()
        .trim()
        .min(1, requiredMessage)
        .max(max, maxMessage);

export const createOrderSchema = z.object({
    senderCity: trimmedString(100, 'Город отправителя обязателен.', 'Город отправителя не может быть длиннее 100 символов.'),
    senderAddress: trimmedString(200, 'Адрес отправителя обязателен.', 'Адрес отправителя не может быть длиннее 200 символов.'),
    receiverCity: trimmedString(100, 'Город получателя обязателен.', 'Город получателя не может быть длиннее 100 символов.'),
    receiverAddress: trimmedString(200, 'Адрес получателя обязателен.', 'Адрес получателя не может быть длиннее 200 символов.'),
    weightKg: z
        .string()
        .min(1, 'Вес обязателен.')
        .regex(WEIGHT_FINAL_PATTERN, 'Вес должен быть числом с не более чем 2 знаками после запятой.')
        .refine((value) => {
            const n = Number(value.replace(',', '.'));
            return n >= 0.01 && n <= 100000;
        }, 'Вес должен быть от 0.01 до 100000 кг.'),
    pickupDate: z
        .string()
        .min(1, 'Дата забора обязательна.')
        .refine((value) => {
            const target = dayjs(value);
            if (!target.isValid()) {
                return false;
            }
            return !target.startOf('day').isBefore(dayjs().startOf('day'));
        }, 'Дата забора не может быть в прошлом.')
});

export const toCreateOrderPayload = (form) => ({
    senderCity: form.senderCity.trim(),
    senderAddress: form.senderAddress.trim(),
    receiverCity: form.receiverCity.trim(),
    receiverAddress: form.receiverAddress.trim(),
    weightKg: Number(form.weightKg.replace(',', '.')),
    pickupDate: form.pickupDate
});
