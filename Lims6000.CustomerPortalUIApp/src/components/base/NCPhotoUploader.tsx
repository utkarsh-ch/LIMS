import React, { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { NCButton, NCIconButton } from './NCButton';
import { NCCard, NCCardBody } from './NCCard';
import { X } from 'lucide-react';

export interface NCPhotoItem {
    id?: string;
    name?: string;
    size?: number;
    file?: File;
    url: string; // preview or remote
}

export interface NCPhotoUploaderProps {
    value?: NCPhotoItem[];
    defaultValue?: NCPhotoItem[];
    onChange?: (items: NCPhotoItem[]) => void;
    onRemove?: (item: NCPhotoItem, index: number) => void;
    onUploadClick?: (files: File[]) => void | Promise<void>;
    accept?: string;
    multiple?: boolean;
    max?: number;
    className?: string;
}

export const NCPhotoUploader: React.FC<NCPhotoUploaderProps> = ({
                                                                    value,
                                                                    defaultValue = [],
                                                                    onChange,
                                                                    onRemove,
                                                                    onUploadClick,
                                                                    accept = 'image/*',
                                                                    multiple = true,
                                                                    max,
                                                                    className,
                                                                }) => {
    const isControlled = value !== undefined;
    const [items, setItems] = useState<NCPhotoItem[]>(defaultValue);
    const inputRef = useRef<HTMLInputElement | null>(null);

    const current = isControlled ? (value as NCPhotoItem[]) : items;

    useEffect(() => {
        if (isControlled) {
            // Sync not needed beyond prop itself
        }
    }, [isControlled, value]);

    const addFiles = useCallback(
        (files: FileList | File[]) => {
            const list = Array.from(files);
            const next = list.map((f) => ({
                id: `${f.name}-${f.size}-${f.lastModified}`,
                name: f.name,
                size: f.size,
                file: f,
                url: URL.createObjectURL(f),
            }));
            let merged = [...current, ...next];
            if (typeof max === 'number') {
                merged = merged.slice(0, max);
            }
            if (!isControlled) setItems(merged);
            onChange?.(merged);
        },
        [current, isControlled, max, onChange]
    );

    // Cleanup object URLs on unmount or when items change in uncontrolled mode
    useEffect(() => {
        return () => {
            if (!isControlled) {
                items.forEach((it) => {
                    if (it.file && it.url?.startsWith('blob:')) URL.revokeObjectURL(it.url);
                });
            }
        };
    }, [isControlled, items]);

    const handleSelect = useCallback((e: React.ChangeEvent<HTMLInputElement>) => {
        if (e.target.files && e.target.files.length) {
            addFiles(e.target.files);
            // reset to allow re-selecting same file name
            e.target.value = '';
        }
    }, [addFiles]);

    const handleDrop = useCallback((e: React.DragEvent<HTMLDivElement>) => {
        e.preventDefault();
        e.stopPropagation();
        if (e.dataTransfer.files && e.dataTransfer.files.length) {
            addFiles(e.dataTransfer.files);
        }
    }, [addFiles]);

    const handleDragOver = useCallback((e: React.DragEvent<HTMLDivElement>) => {
        e.preventDefault();
        e.stopPropagation();
    }, []);

    const canAddMore = useMemo(() => (typeof max === 'number' ? current.length < max : true), [current.length, max]);

    return (
        <div className={className}>
            <input
                ref={inputRef}
                type="file"
                accept={accept}
                multiple={multiple}
                className="hidden"
                onChange={handleSelect}
            />

            <div
                className="rounded-medium border border-dashed border-divider bg-content1 px-4 py-6 text-center"
                onDrop={handleDrop}
                onDragOver={handleDragOver}
            >
                <div className="text-sm text-default-500 mb-3">Drag and drop photos here</div>
                <div className="flex items-center justify-center gap-2">
                    <NCButton size="sm" color="primary" onClick={() => inputRef.current?.click()} disabled={!canAddMore}>
                        Add Photos
                    </NCButton>
                    {onUploadClick && (
                        <NCButton
                            size="sm"
                            variant="bordered"
                            onClick={() => {
                                const files = current.map((i) => i.file).filter(Boolean) as File[];
                                onUploadClick?.(files);
                            }}
                            disabled={current.length === 0}
                        >
                            Upload
                        </NCButton>
                    )}
                </div>
                {typeof max === 'number' && (
                    <div className="mt-2 text-xs text-default-500">{current.length}/{max} selected</div>
                )}
            </div>

            {current.length > 0 && (
                <div className="mt-4 grid grid-cols-2 sm:grid-cols-3 gap-3">
                    {current.map((item, idx) => (
                        <NCCard key={item.id || item.url} className="overflow-hidden">
                            <NCCardBody className="p-0">
                                <div className="relative">
                                    <img src={item.url} alt={item.name || `photo-${idx}`} className="w-full h-28 object-cover" />
                                    <div className="absolute top-1 right-1">
                                        <NCIconButton
                                            aria-label="Remove photo"
                                            size="sm"
                                            onClick={() => {
                                                const next = current.filter((_, i) => i !== idx);
                                                if (!isControlled) setItems(next);
                                                onChange?.(next);
                                                onRemove?.(item, idx);
                                                if (item.file && item.url?.startsWith('blob:')) URL.revokeObjectURL(item.url);
                                            }}
                                        >
                                            <X className="w-4 h-4" />
                                        </NCIconButton>
                                    </div>
                                </div>
                            </NCCardBody>
                        </NCCard>
                    ))}
                </div>
            )}
        </div>
    );
};

export default NCPhotoUploader;