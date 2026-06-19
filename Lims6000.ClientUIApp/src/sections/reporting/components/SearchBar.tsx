import React from 'react';
import { Input } from 'antd';
import { SearchOutlined, CloseOutlined } from '@ant-design/icons';

interface SearchBarProps {
    value: string;
    onChange: (value: string) => void;
    onSearch: () => void;
    placeholder?: string;
    loading?: boolean;
}

const SearchBar: React.FC<SearchBarProps> = ({
    value,
    onChange,
    onSearch,
    placeholder = "Search by order #, sample ID, lab ID, product, client, or assay status (e.g. 'Heavy Metals in prog')",
    loading = false
}) => {
    const handleKeyPress = (e: React.KeyboardEvent) => {
        if (e.key === 'Enter') {
            onSearch();
        }
    };

    const handleClear = () => {
        onChange('');
        onSearch(); // Trigger search to show all results
    };

    return (
        <div>
            <Input
                size="large"
                placeholder={placeholder}
                value={value}
                onChange={(e) => onChange(e.target.value)}
                onKeyPress={handleKeyPress}
                prefix={<SearchOutlined />}
                suffix={value ? 
                    <CloseOutlined 
                        onClick={handleClear}
                        style={{ 
                            cursor: 'pointer', 
                            color: '#bfbfbf',
                            fontSize: '12px'
                        }} 
                    /> : null
                }
                style={{ width: '100%' }}
            />
        </div>
    );
};

export default SearchBar;