import { DayPicker } from 'react-day-picker';
import { ru } from 'date-fns/locale';
import 'react-day-picker/dist/style.css';
import dayjs from 'dayjs';
import { Popover } from './Popover';

const currentYear = new Date().getFullYear();
const startMonth = new Date(currentYear - 5, 0, 1);
const endMonth = new Date(currentYear + 10, 11, 31);

const parseValue = (value) => {
    if (!value) {
        return undefined;
    }
    const parsed = dayjs(value);
    return parsed.isValid() ? parsed.toDate() : undefined;
};

export const DatePicker = ({ value, onChange, error = false, placeholder = 'дд.мм.гггг' }) => {
    const selected = parseValue(value);
    const display = selected ? dayjs(selected).format('DD.MM.YYYY') : '';
    const borderClass = error ? 'border-red-400 focus:ring-red-300' : 'border-slate-300 focus:ring-slate-300';
    const triggerClassName = `flex w-full cursor-pointer items-center justify-between gap-2 rounded-md border bg-white px-3 py-2 text-sm text-slate-900 hover:border-slate-400 focus:outline-none focus:ring-2 ${borderClass}`;

    return (
        <Popover
            triggerClassName={triggerClassName}
            renderTrigger={({ close }) => (
                <>
                    <span className={display ? '' : 'text-slate-400'}>{display || placeholder}</span>
                    {selected ? (
                        <button
                            type="button"
                            onClick={(event) => {
                                event.stopPropagation();
                                onChange('');
                                close();
                            }}
                            className="text-slate-400 hover:text-slate-600"
                            aria-label="Очистить"
                        >
                            ×
                        </button>
                    ) : null}
                </>
            )}
        >
            {({ close }) => (
                <DayPicker
                    mode="single"
                    selected={selected}
                    onSelect={(date) => {
                        if (!date) {
                            onChange('');
                            return;
                        }
                        onChange(dayjs(date).format('YYYY-MM-DD'));
                        close();
                    }}
                    captionLayout="dropdown"
                    startMonth={startMonth}
                    endMonth={endMonth}
                    locale={ru}
                />
            )}
        </Popover>
    );
};
