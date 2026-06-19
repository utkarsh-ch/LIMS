import React from 'react';
import { Button, Badge, Space, Tabs, theme } from 'antd';
import type { TabsProps } from 'antd';
import { InfoCircleOutlined } from '@ant-design/icons';
import { TabKey, SampleStatusCountsRs } from '../types';

interface SampleReportingTabsProps {
    activeTab: TabKey;
    onChange: (key: TabKey) => void;
    statusCounts?: SampleStatusCountsRs;
    loading?: boolean;
    currentSampleCount?: number;
    totalSampleCount?: number;
}

const SampleReportingTabs: React.FC<SampleReportingTabsProps> = ({
    activeTab,
    onChange,
    statusCounts,
    loading = false,
    currentSampleCount = 0,
    totalSampleCount = 0
}) => {
    const { token } = theme.useToken();

    const buttonItems = [
        {
            key: 'DueToday' as TabKey,
            label: 'Due Today',
            count: statusCounts?.dueToday,
            color: '#faad14',
            activeColor: '#ffcccb'
        },
        {
            key: 'DueTomorrow' as TabKey,
            label: 'Due Tomorrow',
            count: statusCounts?.dueTomorrow,
            color: '#1677ff',
            activeColor: '#ffffe0'
        },
        {
            key: 'DPMEarlyStart' as TabKey,
            label: 'DPM Early Start',
            count: statusCounts?.dpmEarlyStart,
            color: '#1677ff',
            activeColor: '#d8b4fe'
        }
    ];

    const tabItems: TabsProps['items'] = [
        {
            key: 'NotReported',
            label: 'Not Reported',
        },
        {
            key: 'Reported',
            label: (
                <span title="Samples reported within the last 30 days">
                    Reported
                    <InfoCircleOutlined
                        style={{ marginLeft: 4, color: token.colorTextTertiary }}
                        title="Samples reported within the last 30 days"
                    />
                </span>
            ),
        },
        {
            key: 'Archive',
            label: (
                <span title="Samples reported more than 30 days ago">
                    Archive
                    <InfoCircleOutlined
                        style={{ marginLeft: 4, color: token.colorTextTertiary }}
                        title="Samples reported more than 30 days ago"
                    />
                </span>
            ),
        },
    ];

    const isButtonActive = buttonItems.some(item => item.key === activeTab);

    return (
        <>
            <style>{`
                .custom-tabs .ant-tabs .ant-tabs-nav::before {
                    border-bottom: none !important;
                    border: none !important;
                }
                .custom-tabs .ant-tabs .ant-tabs-nav {
                    margin: 0;
                    border: none !important;
                }
                .custom-tabs .ant-tabs .ant-tabs-nav .ant-tabs-nav-wrap::before {
                    border: none !important;
                }
                .custom-tabs .ant-tabs .ant-tabs-nav .ant-tabs-nav-wrap::after {
                    border: none !important;
                }
                .custom-tabs .ant-tabs-ink-bar {
                    display: block !important;
                }
                .custom-tabs .ant-tabs .ant-tabs-tab {
                    border: none !important;
                }
            `}</style>
            <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
            <Space size="small">
                {buttonItems.map((item) => (
                    <Button
                        key={item.key}
                        type="default"
                        onClick={() => {
                            if (activeTab === item.key) {
                                onChange('NotReported');
                            } else {
                                onChange(item.key);
                            }
                        }}
                        style={{
                            borderRadius: '6px',
                            fontWeight: activeTab === item.key ? '500' : '400',
                            backgroundColor: activeTab === item.key ? item.activeColor : token.colorBgTextHover,
                            border: activeTab === item.key ? `1px solid ${item.activeColor}` : 'none',
                            color: activeTab === item.key ? token.colorText : token.colorTextSecondary,
                            boxShadow: 'none'
                        }}
                    >
                        {item.label}
                    </Button>
                ))}
            </Space>

            <div className="custom-tabs">
                <Tabs
                    activeKey={isButtonActive ? undefined : activeTab}
                    onChange={(key) => onChange(key as TabKey)}
                    items={tabItems}
                    size="large"
                    style={{ marginBottom: 0 }}
                />
            </div>

            {isButtonActive && (
                <div style={{
                    color: token.colorTextTertiary,
                    fontSize: '14px',
                    marginLeft: '16px',
                    alignSelf: 'center'
                }}>
                    Showing {currentSampleCount} of {totalSampleCount} samples
                </div>
            )}
            </div>
        </>
    );
};

export default SampleReportingTabs;