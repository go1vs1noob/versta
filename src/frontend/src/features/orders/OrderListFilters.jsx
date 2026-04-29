import { Input } from '../../components/Input';
import { WeightInput } from '../../components/WeightInput';
import { DateRangeFilter } from './DateRangeFilter';

export const OrderListFilters = ({ filters, onChange }) => {
    const set = (patch) => onChange({ ...filters, ...patch });

    return (
        <tr className="bg-slate-50">
            <td className="px-4 py-2">
                <Input
                    placeholder="Поиск..."
                    value={filters.number}
                    onChange={(e) => set({ number: e.target.value })}
                />
            </td>
            <td className="px-4 py-2">
                <Input
                    placeholder="Город..."
                    value={filters.senderCity}
                    onChange={(e) => set({ senderCity: e.target.value })}
                />
            </td>
            <td className="px-4 py-2">
                <Input
                    placeholder="Город..."
                    value={filters.receiverCity}
                    onChange={(e) => set({ receiverCity: e.target.value })}
                />
            </td>
            <td className="px-4 py-2">
                <div className="flex gap-2">
                    <WeightInput
                        placeholder="от"
                        value={filters.weightFrom}
                        onChange={(value) => set({ weightFrom: value })}
                        className="w-20"
                    />
                    <WeightInput
                        placeholder="до"
                        value={filters.weightTo}
                        onChange={(value) => set({ weightTo: value })}
                        className="w-20"
                    />
                </div>
            </td>
            <td className="px-4 py-2">
                <DateRangeFilter
                    value={filters.pickupRange}
                    onChange={(range) => set({ pickupRange: range })}
                />
            </td>
        </tr>
    );
};
