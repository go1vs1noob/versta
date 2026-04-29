import { DayPicker } from 'react-day-picker';
import { ru } from 'date-fns/locale';
import 'react-day-picker/dist/style.css';
import { Popover } from '../../components/Popover';
import { formatPickupDateCompact } from '../../lib/format';

const currentYear = new Date().getFullYear();
const startMonth = new Date(currentYear - 5, 0, 1);
const endMonth = new Date(currentYear + 10, 11, 31);

const triggerClassName =
    'flex w-full cursor-pointer items-center justify-between gap-2 rounded-md border border-slate-300 bg-white px-3 py-2 text-sm text-slate-900 hover:border-slate-400 focus:outline-none focus:ring-2 focus:ring-slate-300';

export const DateRangeFilter = ({ value, onChange }) => {
    const hasFrom = Boolean(value?.from);
    const hasTo = Boolean(value?.to);
    const isCompleteRange = hasFrom && hasTo;

    let display = '';
    if (isCompleteRange) {
        display = `${formatPickupDateCompact(value.from)} – ${formatPickupDateCompact(value.to)}`;
    } else if (hasFrom) {
        display = `${formatPickupDateCompact(value.from)} – ...`;
    }

    return (
        <Popover
            triggerClassName={triggerClassName}
            renderTrigger={({ close }) => (
                <>
                    <span className={display ? '' : 'text-slate-400'}>{display || 'mm/dd/yyyy'}</span>
                    {isCompleteRange ? (
                        <button
                            type="button"
                            onClick={(event) => {
                                event.stopPropagation();
                                onChange(null);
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
                <>
                    <DayPicker
                        mode="range"
                        selected={value ?? undefined}
                        onSelect={(range) => onChange(range ?? null)}
                        numberOfMonths={1}
                        captionLayout="dropdown"
                        startMonth={startMonth}
                        endMonth={endMonth}
                        locale={ru}
                    />
                    <div className="mt-3 flex items-center justify-end gap-2 border-t border-slate-200 pt-3">
                        <button
                            type="button"
                            onClick={() => onChange(null)}
                            className="rounded-md px-3 py-1.5 text-sm text-slate-600 hover:bg-slate-100"
                            disabled={!hasFrom}
                        >
                            Сбросить
                        </button>
                        <button
                            type="button"
                            onClick={close}
                            className="rounded-md bg-slate-900 px-3 py-1.5 text-sm font-medium text-white hover:bg-slate-800"
                        >
                            Готово
                        </button>
                    </div>
                </>
            )}
        </Popover>
    );
};
