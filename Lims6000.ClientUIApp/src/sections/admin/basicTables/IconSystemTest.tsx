// IconSystemTest.tsx - Test component for the icon system
// This demonstrates all icon expression formats working properly

import React, { useState } from 'react';
import { Card, Space, Typography, Input, Button, Divider, Row, Col, Tag, Tooltip } from 'antd';
import { 
  IconRenderer, 
  FluentUIIcon, 
  EmojiIcon, 
  AntIcon, 
  CustomIcon,
  parseIconExpression,
  searchAllIcons,
  getIconSuggestions,
  validateIconExpression
} from './IconSystem';

const { Title, Text, Paragraph } = Typography;
const { Search } = Input;

const IconSystemTest: React.FC = () => {
  const [searchTerm, setSearchTerm] = useState('');
  const [testExpression, setTestExpression] = useState('Icons.Regular.Size16.Settings');
  const [searchResults, setSearchResults] = useState<any[]>([]);

  // Test icon expressions covering all types
  const testExpressions = [
    // FluentUI Icons
    'Icons.Regular.Size16.Settings',
    'Icons.Regular.Size16.Home',
    'Icons.Regular.Size16.Database',
    'Icons.Regular.Size16.Beaker',
    'Icons.Filled.Size16.Settings',
    'Icons.Filled.Size16.Home',
    
    // Emojis
    'Emojis.People.Default.Default.SmilingFace',
    'Emojis.People.Default.Default.ThumbsUp',
    'Emojis.Objects.Default.Default.Microscope',
    'Emojis.Objects.Default.Default.TestTube',
    'Emojis.Objects.Default.Default.Computer',
    'Emojis.Symbols.Default.Default.CheckMark',
    'Emojis.Nature.Default.Default.Herb',
    
    // Ant Design Icons
    'AntIcons.Outlined.SettingOutlined',
    'AntIcons.Outlined.HomeOutlined',
    'AntIcons.Outlined.DatabaseOutlined',
    'AntIcons.Outlined.ExperimentOutlined',
    'AntIcons.Outlined.UserOutlined',
    'AntIcons.Filled.CheckCircleFilled',
    'AntIcons.TwoTone.HomeTwoTone',
    
    // Custom SVG Icons
    'Custom.Lab.Microscope',
    'Custom.Lab.TestTube',
    'Custom.Lab.Beaker',
    'Custom.Cannabis.Leaf',
    'Custom.Quality.Certificate',
    'Custom.Storage.Freezer',
    'Custom.Instruments.HPLC',
    
    // Simple fallback (should become Ant Design)
    'Settings',
    'Home',
    'User'
  ];

  // Handle search
  const handleSearch = (term: string) => {
    setSearchTerm(term);
    if (term.trim()) {
      const results = searchAllIcons(term, 15);
      setSearchResults(results);
    } else {
      setSearchResults([]);
    }
  };

  // Parse and validate test expression
  const parsedExpression = parseIconExpression(testExpression);
  const validationResult = validateIconExpression(testExpression);

  return (
    <div style={{ padding: 24, maxWidth: 1200, margin: '0 auto' }}>
      <Title level={2}>Icon System Test & Documentation</Title>
      <Paragraph>
        This component demonstrates the comprehensive icon system that emulates the Blazor 
        FluentUI/Emoji dual rendering approach with support for multiple icon libraries.
      </Paragraph>

      {/* Expression Testing */}
      <Card title="Icon Expression Testing" style={{ marginBottom: 24 }}>
        <Space direction="vertical" style={{ width: '100%' }}>
          <div>
            <Text strong>Test Expression:</Text>
            <Input 
              value={testExpression}
              onChange={(e) => setTestExpression(e.target.value)}
              placeholder="Enter icon expression"
              style={{ marginTop: 8 }}
            />
          </div>
          
          <Row gutter={16}>
            <Col span={8}>
              <Card size="small" title="Rendered Icon">
                <div style={{ textAlign: 'center', padding: 20 }}>
                  <IconRenderer 
                    iconExpression={testExpression} 
                    size={32} 
                    color="#1890ff"
                  />
                </div>
              </Card>
            </Col>
            <Col span={8}>
              <Card size="small" title="Parsed Expression">
                <Text code style={{ fontSize: 12 }}>
                  {JSON.stringify(parsedExpression, null, 2)}
                </Text>
              </Card>
            </Col>
            <Col span={8}>
              <Card size="small" title="Validation">
                <Space direction="vertical">
                  <Tag color={validationResult.isValid ? 'green' : 'red'}>
                    {validationResult.isValid ? 'Valid' : 'Invalid'}
                  </Tag>
                  {validationResult.type && <Text>Type: {validationResult.type}</Text>}
                  {validationResult.error && <Text type="danger">{validationResult.error}</Text>}
                </Space>
              </Card>
            </Col>
          </Row>
        </Space>
      </Card>

      {/* All Expression Types Demo */}
      <Card title="All Expression Types Demo" style={{ marginBottom: 24 }}>
        <Row gutter={[16, 16]}>
          {testExpressions.map((expression, index) => {
            const parsed = parseIconExpression(expression);
            return (
              <Col span={8} key={index}>
                <Card 
                  size="small"
                  className={!parsed.isValid ? 'error-card' : ''}
                >
                  <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                    <IconRenderer 
                      iconExpression={expression} 
                      size={20}
                      color={parsed.isValid ? '#1890ff' : '#ff4d4f'}
                    />
                    <div style={{ flex: 1, minWidth: 0 }}>
                      <Text style={{ fontSize: 11 }} ellipsis>
                        {expression}
                      </Text>
                      <br />
                      <Tag size="small" color={parsed.isValid ? 'green' : 'red'}>
                        {parsed.type}
                      </Tag>
                    </div>
                  </div>
                </Card>
              </Col>
            );
          })}
        </Row>
      </Card>

      {/* Icon Search */}
      <Card title="Icon Search" style={{ marginBottom: 24 }}>
        <Space direction="vertical" style={{ width: '100%' }}>
          <Search
            placeholder="Search icons by keyword (e.g., 'lab', 'home', 'settings')"
            onSearch={handleSearch}
            style={{ marginBottom: 16 }}
          />
          
          {searchResults.length > 0 && (
            <Row gutter={[8, 8]}>
              {searchResults.map((result, index) => (
                <Col span={12} key={index}>
                  <Card size="small" hoverable onClick={() => setTestExpression(result.expression)}>
                    <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                      <IconRenderer iconExpression={result.expression} size={16} />
                      <div>
                        <Text strong>{result.name}</Text>
                        <br />
                        <Text type="secondary" style={{ fontSize: 11 }}>
                          {result.expression}
                        </Text>
                        <br />
                        <Tag size="small" color="blue">{result.type}</Tag>
                      </div>
                    </div>
                  </Card>
                </Col>
              ))}
            </Row>
          )}
        </Space>
      </Card>

      {/* Context Suggestions */}
      <Card title="Context-Based Suggestions" style={{ marginBottom: 24 }}>
        <Space direction="vertical" style={{ width: '100%' }}>
          {['lab', 'admin', 'quality', 'navigation', 'general'].map(context => (
            <div key={context}>
              <Text strong style={{ textTransform: 'capitalize' }}>{context} Icons:</Text>
              <div style={{ marginTop: 8, marginBottom: 16 }}>
                <Space wrap>
                  {getIconSuggestions(context as any).slice(0, 6).map((suggestion, index) => (
                    <Tooltip key={index} title={suggestion}>
                      <Button
                        size="small"
                        icon={<IconRenderer iconExpression={suggestion} size={16} />}
                        onClick={() => setTestExpression(suggestion)}
                      >
                        {suggestion.split('.').pop()}
                      </Button>
                    </Tooltip>
                  ))}
                </Space>
              </div>
            </div>
          ))}
        </Space>
      </Card>

      {/* Convenience Components */}
      <Card title="Convenience Components" style={{ marginBottom: 24 }}>
        <Row gutter={[16, 16]}>
          <Col span={6}>
            <Card size="small" title="FluentUI">
              <Space direction="vertical" align="center">
                <FluentUIIcon name="Settings" variant="Regular" size="Size16" />
                <FluentUIIcon name="Home" variant="Filled" size="Size20" />
                <Text style={{ fontSize: 11 }}>FluentUIIcon</Text>
              </Space>
            </Card>
          </Col>
          <Col span={6}>
            <Card size="small" title="Emoji">
              <Space direction="vertical" align="center">
                <EmojiIcon name="Microscope" group="Objects" />
                <EmojiIcon name="SmilingFace" group="People" />
                <Text style={{ fontSize: 11 }}>EmojiIcon</Text>
              </Space>
            </Card>
          </Col>
          <Col span={6}>
            <Card size="small" title="Ant Design">
              <Space direction="vertical" align="center">
                <AntIcon name="SettingOutlined" variant="Outlined" />
                <AntIcon name="HomeFilled" variant="Filled" />
                <Text style={{ fontSize: 11 }}>AntIcon</Text>
              </Space>
            </Card>
          </Col>
          <Col span={6}>
            <Card size="small" title="Custom SVG">
              <Space direction="vertical" align="center">
                <CustomIcon name="Microscope" category="Lab" />
                <CustomIcon name="Certificate" category="Quality" />
                <Text style={{ fontSize: 11 }}>CustomIcon</Text>
              </Space>
            </Card>
          </Col>
        </Row>
      </Card>

      {/* Format Documentation */}
      <Card title="Expression Format Documentation">
        <Space direction="vertical" style={{ width: '100%' }}>
          <div>
            <Title level={4}>FluentUI Icons</Title>
            <Text code>Icons.{'{Variant}'}.{'{Size}'}.{'{IconName}'}</Text>
            <br />
            <Text type="secondary">Example: Icons.Regular.Size16.Settings</Text>
            <br />
            <Text type="secondary">Variants: Regular, Filled | Sizes: Size16, Size20, Size24, Size32</Text>
          </div>
          
          <Divider />
          
          <div>
            <Title level={4}>Emojis</Title>
            <Text code>Emojis.{'{Group}'}.{'{Style}'}.{'{Skintone}'}.{'{EmojiName}'}</Text>
            <br />
            <Text type="secondary">Example: Emojis.People.Default.Default.SmilingFace</Text>
            <br />
            <Text type="secondary">Groups: People, Objects, Nature, Symbols, etc.</Text>
          </div>
          
          <Divider />
          
          <div>
            <Title level={4}>Ant Design Icons</Title>
            <Text code>AntIcons.{'{Variant}'}.{'{IconName}'}</Text>
            <br />
            <Text type="secondary">Example: AntIcons.Outlined.SettingOutlined</Text>
            <br />
            <Text type="secondary">Variants: Outlined, Filled, TwoTone</Text>
          </div>
          
          <Divider />
          
          <div>
            <Title level={4}>Custom SVG Icons</Title>
            <Text code>Custom.{'{Category}'}.{'{IconName}'}</Text>
            <br />
            <Text type="secondary">Example: Custom.Lab.Microscope</Text>
            <br />
            <Text type="secondary">Categories: Lab, Cannabis, Quality, Storage, Instruments</Text>
          </div>
        </Space>
      </Card>
    </div>
  );
};

export default IconSystemTest;