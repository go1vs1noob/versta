import { Controller, useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useNavigate } from 'react-router-dom';
import { toast } from 'sonner';
import { Field } from '../../components/Field';
import { Input } from '../../components/Input';
import { Button } from '../../components/Button';
import { Spinner } from '../../components/Spinner';
import { DatePicker } from '../../components/DatePicker';
import { WeightInput } from '../../components/WeightInput';
import { useCreateOrder } from '../../hooks/useCreateOrder';
import { createOrderSchema, toCreateOrderPayload } from './schemas';

const FORM_FIELDS = new Set([
    'senderCity',
    'senderAddress',
    'receiverCity',
    'receiverAddress',
    'weightKg',
    'pickupDate'
]);

export const CreateOrderForm = () => {
    const navigate = useNavigate();
    const mutation = useCreateOrder();

    const {
        register,
        control,
        handleSubmit,
        setError,
        formState: { errors, isSubmitting }
    } = useForm({
        resolver: zodResolver(createOrderSchema),
        defaultValues: {
            senderCity: '',
            senderAddress: '',
            receiverCity: '',
            receiverAddress: '',
            weightKg: '',
            pickupDate: ''
        }
    });

    const onSubmit = handleSubmit((data) => {
        const payload = toCreateOrderPayload(data);
        mutation.mutate(payload, {
            onError: (error) => {
                if (error?.kind === 'validation') {
                    Object.entries(error.fieldErrors ?? {}).forEach(([field, messages]) => {
                        const message = messages[0];
                        if (FORM_FIELDS.has(field)) {
                            setError(field, { message });
                        } else {
                            setError(`root.${field}`, { message });
                        }
                    });
                    toast.error('Проверьте заполненные поля');
                    return;
                }
                toast.error(error?.message ?? 'Не удалось создать заказ');
            }
        });
    });

    const rootMessages = errors.root
        ? Object.values(errors.root)
              .map((entry) => entry?.message)
              .filter(Boolean)
        : [];

    const isPending = mutation.isPending || isSubmitting;

    return (
        <form onSubmit={onSubmit} className="space-y-6">
            <div className="space-y-1">
                <h1 className="text-2xl font-semibold text-slate-900">Новый заказ</h1>
                <p className="text-slate-500">Заполните данные о пунктах отправления, получения и груза.</p>
            </div>

            <div className="space-y-6 border-t border-slate-200 pt-6">
                <div className="grid grid-cols-1 gap-x-6 gap-y-4 md:grid-cols-[220px_1fr_1fr]">
                    <div>
                        <h2 className="text-base font-semibold text-slate-900">Отправитель</h2>
                        <p className="text-sm text-slate-500">Откуда забрать груз.</p>
                    </div>
                    <Field label="Город" error={errors.senderCity?.message}>
                        <Input placeholder="Москва" error={Boolean(errors.senderCity)} {...register('senderCity')} />
                    </Field>
                    <Field label="Адрес" error={errors.senderAddress?.message}>
                        <Input
                            placeholder="ул. Тверская, 12"
                            error={Boolean(errors.senderAddress)}
                            {...register('senderAddress')}
                        />
                    </Field>
                </div>

                <div className="grid grid-cols-1 gap-x-6 gap-y-4 md:grid-cols-[220px_1fr_1fr]">
                    <div>
                        <h2 className="text-base font-semibold text-slate-900">Получатель</h2>
                        <p className="text-sm text-slate-500">Куда доставить груз.</p>
                    </div>
                    <Field label="Город" error={errors.receiverCity?.message}>
                        <Input
                            placeholder="Санкт-Петербург"
                            error={Boolean(errors.receiverCity)}
                            {...register('receiverCity')}
                        />
                    </Field>
                    <Field label="Адрес" error={errors.receiverAddress?.message}>
                        <Input
                            placeholder="Невский пр., 88"
                            error={Boolean(errors.receiverAddress)}
                            {...register('receiverAddress')}
                        />
                    </Field>
                </div>

                <div className="grid grid-cols-1 gap-x-6 gap-y-4 md:grid-cols-[220px_1fr_1fr]">
                    <div>
                        <h2 className="text-base font-semibold text-slate-900">Груз</h2>
                        <p className="text-sm text-slate-500">Вес и дата забора.</p>
                    </div>
                    <Field label="Вес, кг" error={errors.weightKg?.message}>
                        <Controller
                            name="weightKg"
                            control={control}
                            render={({ field }) => (
                                <WeightInput
                                    value={field.value}
                                    onChange={field.onChange}
                                    onBlur={field.onBlur}
                                    error={Boolean(errors.weightKg)}
                                    placeholder="0.00"
                                />
                            )}
                        />
                    </Field>
                    <Field label="Дата забора" error={errors.pickupDate?.message}>
                        <Controller
                            name="pickupDate"
                            control={control}
                            render={({ field }) => (
                                <DatePicker
                                    value={field.value}
                                    onChange={field.onChange}
                                    error={Boolean(errors.pickupDate)}
                                />
                            )}
                        />
                    </Field>
                </div>
            </div>

            {rootMessages.length > 0 ? (
                <div className="rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
                    {rootMessages.map((message, index) => (
                        <div key={index}>{message}</div>
                    ))}
                </div>
            ) : null}

            <div className="flex items-center justify-end gap-3 border-t border-slate-200 pt-6">
                <Button type="button" variant="secondary" onClick={() => navigate('/orders')} disabled={isPending}>
                    Отмена
                </Button>
                <Button type="submit" disabled={isPending}>
                    {isPending ? <Spinner className="mr-2 border-white/40 border-t-white" /> : null}
                    Создать заказ
                </Button>
            </div>
        </form>
    );
};
