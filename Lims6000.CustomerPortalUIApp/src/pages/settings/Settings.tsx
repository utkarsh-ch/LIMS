import React, { useState } from 'react';
import { ChevronDown } from 'lucide-react';
import { NCSwitch, NCCard, NCCardHeader, NCCardBody, NCButton, NCInput, NCTextarea, NCCheckbox } from '../../components/base';
import { SettingsTabs } from './components/SettingsTabs';
import { AddressesTab } from './components/AddressesTab';
import { PickupTab } from './components/PickupTab';
import { LicensesTab } from './components/LicensesTab';
import { ExportTab } from './components/ExportTab';
import { RegulatorsTab } from './components/RegulatorsTab';
import { CredentialsTab } from './components/CredentialsTab';
import { TeamTab } from './components/TeamTab';
import { MenuTab } from './components/MenuTab';
import { InvitesTab } from './components/InvitesTab';
import { TeamsTab } from './components/TeamsTab';

const Settings: React.FC = () => {
  // Toggle between User and Lab settings
  const [settingsMode, setSettingsMode] = useState<'user' | 'lab'>('user');
  const [activeTab, setActiveTab] = useState('general');
  const [userActiveTab, setUserActiveTab] = useState('profile');
  
  // User settings state
  const [selectedCountry, setSelectedCountry] = useState({
    code: 'US',
    name: 'United States',
    dialCode: '+1',
    flag: '🇺🇸'
  });
  const [isDropdownOpen, setIsDropdownOpen] = useState(false);
  const [phoneNumber, setPhoneNumber] = useState('');

  const countries = [
    { code: 'AD', name: 'Andorra', dialCode: '+376', flag: '🇦🇩' },
    { code: 'AE', name: 'United Arab Emirates', dialCode: '+971', flag: '🇦🇪' },
    { code: 'AF', name: 'Afghanistan', dialCode: '+93', flag: '🇦🇫' },
    { code: 'AG', name: 'Antigua and Barbuda', dialCode: '+1268', flag: '🇦🇬' },
    { code: 'AI', name: 'Anguilla', dialCode: '+1264', flag: '🇦🇮' },
    { code: 'AL', name: 'Albania', dialCode: '+355', flag: '🇦🇱' },
    { code: 'AM', name: 'Armenia', dialCode: '+374', flag: '🇦🇲' },
    { code: 'AO', name: 'Angola', dialCode: '+244', flag: '🇦🇴' },
    { code: 'AQ', name: 'Antarctica', dialCode: '+672', flag: '🇦🇶' },
    { code: 'AR', name: 'Argentina', dialCode: '+54', flag: '🇦🇷' },
    { code: 'AS', name: 'American Samoa', dialCode: '+1684', flag: '🇦🇸' },
    { code: 'AT', name: 'Austria', dialCode: '+43', flag: '🇦🇹' },
    { code: 'AU', name: 'Australia', dialCode: '+61', flag: '🇦🇺' },
    { code: 'AW', name: 'Aruba', dialCode: '+297', flag: '🇦🇼' },
    { code: 'AX', name: 'Åland Islands', dialCode: '+358', flag: '🇦🇽' },
    { code: 'AZ', name: 'Azerbaijan', dialCode: '+994', flag: '🇦🇿' },
    { code: 'BA', name: 'Bosnia and Herzegovina', dialCode: '+387', flag: '🇧🇦' },
    { code: 'BB', name: 'Barbados', dialCode: '+1246', flag: '🇧🇧' },
    { code: 'BD', name: 'Bangladesh', dialCode: '+880', flag: '🇧🇩' },
    { code: 'BE', name: 'Belgium', dialCode: '+32', flag: '🇧🇪' },
    { code: 'BF', name: 'Burkina Faso', dialCode: '+226', flag: '🇧🇫' },
    { code: 'BG', name: 'Bulgaria', dialCode: '+359', flag: '🇧🇬' },
    { code: 'BH', name: 'Bahrain', dialCode: '+973', flag: '🇧🇭' },
    { code: 'BI', name: 'Burundi', dialCode: '+257', flag: '🇧🇮' },
    { code: 'BJ', name: 'Benin', dialCode: '+229', flag: '🇧🇯' },
    { code: 'BL', name: 'Saint Barthélemy', dialCode: '+590', flag: '🇧🇱' },
    { code: 'BM', name: 'Bermuda', dialCode: '+1441', flag: '🇧🇲' },
    { code: 'BN', name: 'Brunei Darussalam', dialCode: '+673', flag: '🇧🇳' },
    { code: 'BO', name: 'Bolivia', dialCode: '+591', flag: '🇧🇴' },
    { code: 'BQ', name: 'Bonaire, Sint Eustatius and Saba', dialCode: '+599', flag: '🇧🇶' },
    { code: 'BR', name: 'Brazil', dialCode: '+55', flag: '🇧🇷' },
    { code: 'BS', name: 'Bahamas', dialCode: '+1242', flag: '🇧🇸' },
    { code: 'BT', name: 'Bhutan', dialCode: '+975', flag: '🇧🇹' },
    { code: 'BV', name: 'Bouvet Island', dialCode: '+47', flag: '🇧🇻' },
    { code: 'BW', name: 'Botswana', dialCode: '+267', flag: '🇧🇼' },
    { code: 'BY', name: 'Belarus', dialCode: '+375', flag: '🇧🇾' },
    { code: 'BZ', name: 'Belize', dialCode: '+501', flag: '🇧🇿' },
    { code: 'CA', name: 'Canada', dialCode: '+1', flag: '🇨🇦' },
    { code: 'CC', name: 'Cocos (Keeling) Islands', dialCode: '+61', flag: '🇨🇨' },
    { code: 'CD', name: 'Congo, Democratic Republic of the', dialCode: '+243', flag: '🇨🇩' },
    { code: 'CF', name: 'Central African Republic', dialCode: '+236', flag: '🇨🇫' },
    { code: 'CG', name: 'Congo', dialCode: '+242', flag: '🇨🇬' },
    { code: 'CH', name: 'Switzerland', dialCode: '+41', flag: '🇨🇭' },
    { code: 'CI', name: 'Côte d\'Ivoire', dialCode: '+225', flag: '🇨🇮' },
    { code: 'CK', name: 'Cook Islands', dialCode: '+682', flag: '🇨🇰' },
    { code: 'CL', name: 'Chile', dialCode: '+56', flag: '🇨🇱' },
    { code: 'CM', name: 'Cameroon', dialCode: '+237', flag: '🇨🇲' },
    { code: 'CN', name: 'China', dialCode: '+86', flag: '🇨🇳' },
    { code: 'CO', name: 'Colombia', dialCode: '+57', flag: '🇨🇴' },
    { code: 'CR', name: 'Costa Rica', dialCode: '+506', flag: '🇨🇷' },
    { code: 'CU', name: 'Cuba', dialCode: '+53', flag: '🇨🇺' },
    { code: 'CV', name: 'Cape Verde', dialCode: '+238', flag: '🇨🇻' },
    { code: 'CW', name: 'Curaçao', dialCode: '+599', flag: '🇨🇼' },
    { code: 'CX', name: 'Christmas Island', dialCode: '+61', flag: '🇨🇽' },
    { code: 'CY', name: 'Cyprus', dialCode: '+357', flag: '🇨🇾' },
    { code: 'CZ', name: 'Czech Republic', dialCode: '+420', flag: '🇨🇿' },
    { code: 'DE', name: 'Germany', dialCode: '+49', flag: '🇩🇪' },
    { code: 'DJ', name: 'Djibouti', dialCode: '+253', flag: '🇩🇯' },
    { code: 'DK', name: 'Denmark', dialCode: '+45', flag: '🇩🇰' },
    { code: 'DM', name: 'Dominica', dialCode: '+1767', flag: '🇩🇲' },
    { code: 'DO', name: 'Dominican Republic', dialCode: '+1', flag: '🇩🇴' },
    { code: 'DZ', name: 'Algeria', dialCode: '+213', flag: '🇩🇿' },
    { code: 'EC', name: 'Ecuador', dialCode: '+593', flag: '🇪🇨' },
    { code: 'EE', name: 'Estonia', dialCode: '+372', flag: '🇪🇪' },
    { code: 'EG', name: 'Egypt', dialCode: '+20', flag: '🇪🇬' },
    { code: 'EH', name: 'Western Sahara', dialCode: '+212', flag: '🇪🇭' },
    { code: 'ER', name: 'Eritrea', dialCode: '+291', flag: '🇪🇷' },
    { code: 'ES', name: 'Spain', dialCode: '+34', flag: '🇪🇸' },
    { code: 'ET', name: 'Ethiopia', dialCode: '+251', flag: '🇪🇹' },
    { code: 'FI', name: 'Finland', dialCode: '+358', flag: '🇫🇮' },
    { code: 'FJ', name: 'Fiji', dialCode: '+679', flag: '🇫🇯' },
    { code: 'FK', name: 'Falkland Islands (Malvinas)', dialCode: '+500', flag: '🇫🇰' },
    { code: 'FM', name: 'Micronesia', dialCode: '+691', flag: '🇫🇲' },
    { code: 'FO', name: 'Faroe Islands', dialCode: '+298', flag: '🇫🇴' },
    { code: 'FR', name: 'France', dialCode: '+33', flag: '🇫🇷' },
    { code: 'GA', name: 'Gabon', dialCode: '+241', flag: '🇬🇦' },
    { code: 'GB', name: 'United Kingdom', dialCode: '+44', flag: '🇬🇧' },
    { code: 'GD', name: 'Grenada', dialCode: '+1473', flag: '🇬🇩' },
    { code: 'GE', name: 'Georgia', dialCode: '+995', flag: '🇬🇪' },
    { code: 'GF', name: 'French Guiana', dialCode: '+594', flag: '🇬🇫' },
    { code: 'GG', name: 'Guernsey', dialCode: '+44', flag: '🇬🇬' },
    { code: 'GH', name: 'Ghana', dialCode: '+233', flag: '🇬🇭' },
    { code: 'GI', name: 'Gibraltar', dialCode: '+350', flag: '🇬🇮' },
    { code: 'GL', name: 'Greenland', dialCode: '+299', flag: '🇬🇱' },
    { code: 'GM', name: 'Gambia', dialCode: '+220', flag: '🇬🇲' },
    { code: 'GN', name: 'Guinea', dialCode: '+224', flag: '🇬🇳' },
    { code: 'GP', name: 'Guadeloupe', dialCode: '+590', flag: '🇬🇵' },
    { code: 'GQ', name: 'Equatorial Guinea', dialCode: '+240', flag: '🇬🇶' },
    { code: 'GR', name: 'Greece', dialCode: '+30', flag: '🇬🇷' },
    { code: 'GS', name: 'South Georgia and the South Sandwich Islands', dialCode: '+500', flag: '🇬🇸' },
    { code: 'GT', name: 'Guatemala', dialCode: '+502', flag: '🇬🇹' },
    { code: 'GU', name: 'Guam', dialCode: '+1671', flag: '🇬🇺' },
    { code: 'GW', name: 'Guinea-Bissau', dialCode: '+245', flag: '🇬🇼' },
    { code: 'GY', name: 'Guyana', dialCode: '+592', flag: '🇬🇾' },
    { code: 'HK', name: 'Hong Kong', dialCode: '+852', flag: '🇭🇰' },
    { code: 'HM', name: 'Heard Island and McDonald Islands', dialCode: '+672', flag: '🇭🇲' },
    { code: 'HN', name: 'Honduras', dialCode: '+504', flag: '🇭🇳' },
    { code: 'HR', name: 'Croatia', dialCode: '+385', flag: '🇭🇷' },
    { code: 'HT', name: 'Haiti', dialCode: '+509', flag: '🇭🇹' },
    { code: 'HU', name: 'Hungary', dialCode: '+36', flag: '🇭🇺' },
    { code: 'ID', name: 'Indonesia', dialCode: '+62', flag: '🇮🇩' },
    { code: 'IE', name: 'Ireland', dialCode: '+353', flag: '🇮🇪' },
    { code: 'IL', name: 'Israel', dialCode: '+972', flag: '🇮🇱' },
    { code: 'IM', name: 'Isle of Man', dialCode: '+44', flag: '🇮🇲' },
    { code: 'IN', name: 'India', dialCode: '+91', flag: '🇮🇳' },
    { code: 'IO', name: 'British Indian Ocean Territory', dialCode: '+246', flag: '🇮🇴' },
    { code: 'IQ', name: 'Iraq', dialCode: '+964', flag: '🇮🇶' },
    { code: 'IR', name: 'Iran', dialCode: '+98', flag: '🇮🇷' },
    { code: 'IS', name: 'Iceland', dialCode: '+354', flag: '🇮🇸' },
    { code: 'IT', name: 'Italy', dialCode: '+39', flag: '🇮🇹' },
    { code: 'JE', name: 'Jersey', dialCode: '+44', flag: '🇯🇪' },
    { code: 'JM', name: 'Jamaica', dialCode: '+1876', flag: '🇯🇲' },
    { code: 'JO', name: 'Jordan', dialCode: '+962', flag: '🇯🇴' },
    { code: 'JP', name: 'Japan', dialCode: '+81', flag: '🇯🇵' },
    { code: 'KE', name: 'Kenya', dialCode: '+254', flag: '🇰🇪' },
    { code: 'KG', name: 'Kyrgyzstan', dialCode: '+996', flag: '🇰🇬' },
    { code: 'KH', name: 'Cambodia', dialCode: '+855', flag: '🇰🇭' },
    { code: 'KI', name: 'Kiribati', dialCode: '+686', flag: '🇰🇮' },
    { code: 'KM', name: 'Comoros', dialCode: '+269', flag: '🇰🇲' },
    { code: 'KN', name: 'Saint Kitts and Nevis', dialCode: '+1869', flag: '🇰🇳' },
    { code: 'KP', name: 'Korea, Democratic People\'s Republic of', dialCode: '+850', flag: '🇰🇵' },
    { code: 'KR', name: 'Korea, Republic of', dialCode: '+82', flag: '🇰🇷' },
    { code: 'KW', name: 'Kuwait', dialCode: '+965', flag: '🇰🇼' },
    { code: 'KY', name: 'Cayman Islands', dialCode: '+1345', flag: '🇰🇾' },
    { code: 'KZ', name: 'Kazakhstan', dialCode: '+7', flag: '🇰🇿' },
    { code: 'LA', name: 'Laos', dialCode: '+856', flag: '🇱🇦' },
    { code: 'LB', name: 'Lebanon', dialCode: '+961', flag: '🇱🇧' },
    { code: 'LC', name: 'Saint Lucia', dialCode: '+1758', flag: '🇱🇨' },
    { code: 'LI', name: 'Liechtenstein', dialCode: '+423', flag: '🇱🇮' },
    { code: 'LK', name: 'Sri Lanka', dialCode: '+94', flag: '🇱🇰' },
    { code: 'LR', name: 'Liberia', dialCode: '+231', flag: '🇱🇷' },
    { code: 'LS', name: 'Lesotho', dialCode: '+266', flag: '🇱🇸' },
    { code: 'LT', name: 'Lithuania', dialCode: '+370', flag: '🇱🇹' },
    { code: 'LU', name: 'Luxembourg', dialCode: '+352', flag: '🇱🇺' },
    { code: 'LV', name: 'Latvia', dialCode: '+371', flag: '🇱🇻' },
    { code: 'LY', name: 'Libya', dialCode: '+218', flag: '🇱🇾' },
    { code: 'MA', name: 'Morocco', dialCode: '+212', flag: '🇲🇦' },
    { code: 'MC', name: 'Monaco', dialCode: '+377', flag: '🇲🇨' },
    { code: 'MD', name: 'Moldova', dialCode: '+373', flag: '🇲🇩' },
    { code: 'ME', name: 'Montenegro', dialCode: '+382', flag: '🇲🇪' },
    { code: 'MF', name: 'Saint Martin (French part)', dialCode: '+590', flag: '🇲🇫' },
    { code: 'MG', name: 'Madagascar', dialCode: '+261', flag: '🇲🇬' },
    { code: 'MH', name: 'Marshall Islands', dialCode: '+692', flag: '🇲🇭' },
    { code: 'MK', name: 'Macedonia', dialCode: '+389', flag: '🇲🇰' },
    { code: 'ML', name: 'Mali', dialCode: '+223', flag: '🇲🇱' },
    { code: 'MM', name: 'Myanmar', dialCode: '+95', flag: '🇲🇲' },
    { code: 'MN', name: 'Mongolia', dialCode: '+976', flag: '🇲🇳' },
    { code: 'MO', name: 'Macao', dialCode: '+853', flag: '🇲🇴' },
    { code: 'MP', name: 'Northern Mariana Islands', dialCode: '+1670', flag: '🇲🇵' },
    { code: 'MQ', name: 'Martinique', dialCode: '+596', flag: '🇲🇶' },
    { code: 'MR', name: 'Mauritania', dialCode: '+222', flag: '🇲🇷' },
    { code: 'MS', name: 'Montserrat', dialCode: '+1664', flag: '🇲🇸' },
    { code: 'MT', name: 'Malta', dialCode: '+356', flag: '🇲🇹' },
    { code: 'MU', name: 'Mauritius', dialCode: '+230', flag: '🇲🇺' },
    { code: 'MV', name: 'Maldives', dialCode: '+960', flag: '🇲🇻' },
    { code: 'MW', name: 'Malawi', dialCode: '+265', flag: '🇲🇼' },
    { code: 'MX', name: 'Mexico', dialCode: '+52', flag: '🇲🇽' },
    { code: 'MY', name: 'Malaysia', dialCode: '+60', flag: '🇲🇾' },
    { code: 'MZ', name: 'Mozambique', dialCode: '+258', flag: '🇲🇿' },
    { code: 'NA', name: 'Namibia', dialCode: '+264', flag: '🇳🇦' },
    { code: 'NC', name: 'New Caledonia', dialCode: '+687', flag: '🇳🇨' },
    { code: 'NE', name: 'Niger', dialCode: '+227', flag: '🇳🇪' },
    { code: 'NF', name: 'Norfolk Island', dialCode: '+672', flag: '🇳🇫' },
    { code: 'NG', name: 'Nigeria', dialCode: '+234', flag: '🇳🇬' },
    { code: 'NI', name: 'Nicaragua', dialCode: '+505', flag: '🇳🇮' },
    { code: 'NL', name: 'Netherlands', dialCode: '+31', flag: '🇳🇱' },
    { code: 'NO', name: 'Norway', dialCode: '+47', flag: '🇳🇴' },
    { code: 'NP', name: 'Nepal', dialCode: '+977', flag: '🇳🇵' },
    { code: 'NR', name: 'Nauru', dialCode: '+674', flag: '🇳🇷' },
    { code: 'NU', name: 'Niue', dialCode: '+683', flag: '🇳🇺' },
    { code: 'NZ', name: 'New Zealand', dialCode: '+64', flag: '🇳🇿' },
    { code: 'OM', name: 'Oman', dialCode: '+968', flag: '🇴🇲' },
    { code: 'PA', name: 'Panama', dialCode: '+507', flag: '🇵🇦' },
    { code: 'PE', name: 'Peru', dialCode: '+51', flag: '🇵🇪' },
    { code: 'PF', name: 'French Polynesia', dialCode: '+689', flag: '🇵🇫' },
    { code: 'PG', name: 'Papua New Guinea', dialCode: '+675', flag: '🇵🇬' },
    { code: 'PH', name: 'Philippines', dialCode: '+63', flag: '🇵🇭' },
    { code: 'PK', name: 'Pakistan', dialCode: '+92', flag: '🇵🇰' },
    { code: 'PL', name: 'Poland', dialCode: '+48', flag: '🇵🇱' },
    { code: 'PM', name: 'Saint Pierre and Miquelon', dialCode: '+508', flag: '🇵🇲' },
    { code: 'PN', name: 'Pitcairn', dialCode: '+872', flag: '🇵🇳' },
    { code: 'PR', name: 'Puerto Rico', dialCode: '+1', flag: '🇵🇷' },
    { code: 'PS', name: 'Palestinian Territory', dialCode: '+970', flag: '🇵🇸' },
    { code: 'PT', name: 'Portugal', dialCode: '+351', flag: '🇵🇹' },
    { code: 'PW', name: 'Palau', dialCode: '+680', flag: '🇵🇼' },
    { code: 'PY', name: 'Paraguay', dialCode: '+595', flag: '🇵🇾' },
    { code: 'QA', name: 'Qatar', dialCode: '+974', flag: '🇶🇦' },
    { code: 'RE', name: 'Réunion', dialCode: '+262', flag: '🇷🇪' },
    { code: 'RO', name: 'Romania', dialCode: '+40', flag: '🇷🇴' },
    { code: 'RS', name: 'Serbia', dialCode: '+381', flag: '🇷🇸' },
    { code: 'RU', name: 'Russia', dialCode: '+7', flag: '🇷🇺' },
    { code: 'RW', name: 'Rwanda', dialCode: '+250', flag: '🇷🇼' },
    { code: 'SA', name: 'Saudi Arabia', dialCode: '+966', flag: '🇸🇦' },
    { code: 'SB', name: 'Solomon Islands', dialCode: '+677', flag: '🇸🇧' },
    { code: 'SC', name: 'Seychelles', dialCode: '+248', flag: '🇸🇨' },
    { code: 'SD', name: 'Sudan', dialCode: '+249', flag: '🇸🇩' },
    { code: 'SE', name: 'Sweden', dialCode: '+46', flag: '🇸🇪' },
    { code: 'SG', name: 'Singapore', dialCode: '+65', flag: '🇸🇬' },
    { code: 'SH', name: 'Saint Helena', dialCode: '+290', flag: '🇸🇭' },
    { code: 'SI', name: 'Slovenia', dialCode: '+386', flag: '🇸🇮' },
    { code: 'SJ', name: 'Svalbard and Jan Mayen', dialCode: '+47', flag: '🇸🇯' },
    { code: 'SK', name: 'Slovakia', dialCode: '+421', flag: '🇸🇰' },
    { code: 'SL', name: 'Sierra Leone', dialCode: '+232', flag: '🇸🇱' },
    { code: 'SM', name: 'San Marino', dialCode: '+378', flag: '🇸🇲' },
    { code: 'SN', name: 'Senegal', dialCode: '+221', flag: '🇸🇳' },
    { code: 'SO', name: 'Somalia', dialCode: '+252', flag: '🇸🇴' },
    { code: 'SR', name: 'Suriname', dialCode: '+597', flag: '🇸🇷' },
    { code: 'SS', name: 'South Sudan', dialCode: '+211', flag: '🇸🇸' },
    { code: 'ST', name: 'Sao Tome and Principe', dialCode: '+239', flag: '🇸🇹' },
    { code: 'SV', name: 'El Salvador', dialCode: '+503', flag: '🇸🇻' },
    { code: 'SX', name: 'Sint Maarten (Dutch part)', dialCode: '+1721', flag: '🇸🇽' },
    { code: 'SY', name: 'Syrian Arab Republic', dialCode: '+963', flag: '🇸🇾' },
    { code: 'SZ', name: 'Swaziland', dialCode: '+268', flag: '🇸🇿' },
    { code: 'TC', name: 'Turks and Caicos Islands', dialCode: '+1649', flag: '🇹🇨' },
    { code: 'TD', name: 'Chad', dialCode: '+235', flag: '🇹🇩' },
    { code: 'TF', name: 'French Southern Territories', dialCode: '+262', flag: '🇹🇫' },
    { code: 'TG', name: 'Togo', dialCode: '+228', flag: '🇹🇬' },
    { code: 'TH', name: 'Thailand', dialCode: '+66', flag: '🇹🇭' },
    { code: 'TJ', name: 'Tajikistan', dialCode: '+992', flag: '🇹🇯' },
    { code: 'TK', name: 'Tokelau', dialCode: '+690', flag: '🇹🇰' },
    { code: 'TL', name: 'Timor-Leste', dialCode: '+670', flag: '🇹🇱' },
    { code: 'TM', name: 'Turkmenistan', dialCode: '+993', flag: '🇹🇲' },
    { code: 'TN', name: 'Tunisia', dialCode: '+216', flag: '🇹🇳' },
    { code: 'TO', name: 'Tonga', dialCode: '+676', flag: '🇹🇴' },
    { code: 'TR', name: 'Turkey', dialCode: '+90', flag: '🇹🇷' },
    { code: 'TT', name: 'Trinidad and Tobago', dialCode: '+1868', flag: '🇹🇹' },
    { code: 'TV', name: 'Tuvalu', dialCode: '+688', flag: '🇹🇻' },
    { code: 'TW', name: 'Taiwan', dialCode: '+886', flag: '🇹🇼' },
    { code: 'TZ', name: 'Tanzania', dialCode: '+255', flag: '🇹🇿' },
    { code: 'UA', name: 'Ukraine', dialCode: '+380', flag: '🇺🇦' },
    { code: 'UG', name: 'Uganda', dialCode: '+256', flag: '🇺🇬' },
    { code: 'UM', name: 'United States Minor Outlying Islands', dialCode: '+1', flag: '🇺🇲' },
    { code: 'US', name: 'United States', dialCode: '+1', flag: '🇺🇸' },
    { code: 'UY', name: 'Uruguay', dialCode: '+598', flag: '🇺🇾' },
    { code: 'UZ', name: 'Uzbekistan', dialCode: '+998', flag: '🇺🇿' },
    { code: 'VA', name: 'Vatican City State', dialCode: '+379', flag: '🇻🇦' },
    { code: 'VC', name: 'Saint Vincent and the Grenadines', dialCode: '+1784', flag: '🇻🇨' },
    { code: 'VE', name: 'Venezuela', dialCode: '+58', flag: '🇻🇪' },
    { code: 'VG', name: 'Virgin Islands, British', dialCode: '+1284', flag: '🇻🇬' },
    { code: 'VI', name: 'Virgin Islands, U.S.', dialCode: '+1340', flag: '🇻🇮' },
    { code: 'VN', name: 'Viet Nam', dialCode: '+84', flag: '🇻🇳' },
    { code: 'VU', name: 'Vanuatu', dialCode: '+678', flag: '🇻🇺' },
    { code: 'WF', name: 'Wallis and Futuna', dialCode: '+681', flag: '🇼🇫' },
    { code: 'WS', name: 'Samoa', dialCode: '+685', flag: '🇼🇸' },
    { code: 'YE', name: 'Yemen', dialCode: '+967', flag: '🇾🇪' },
    { code: 'YT', name: 'Mayotte', dialCode: '+262', flag: '🇾🇹' },
    { code: 'ZA', name: 'South Africa', dialCode: '+27', flag: '🇿🇦' },
    { code: 'ZM', name: 'Zambia', dialCode: '+260', flag: '🇿🇲' },
    { code: 'ZW', name: 'Zimbabwe', dialCode: '+263', flag: '🇿🇼' },
  ];

  const handleCountrySelect = (country: typeof selectedCountry) => {
    setSelectedCountry(country);
    setIsDropdownOpen(false);
  };

  const renderGeneralTab = () => (
    <div className="grid grid-cols-1 lg:grid-cols-2 gap-6 h-fit bg-transparent">
      {/* Left Column */}
      <div className="space-y-6">
        {/* Organization Details */}
        <NCCard>
          <NCCardHeader>
            <h3 className="text-lg font-semibold text-foreground">Organization Details</h3>
          </NCCardHeader>
          <NCCardBody className="space-y-4">
            <div className="text-center mb-4">
              <div className="w-16 h-16 bg-content2 rounded-full inline-flex items-center justify-center text-2xl mb-2">
                🔥
              </div>
              <p className="text-xs text-default-500">PNG, JPG up to 1MB</p>
            </div>
            
            <NCInput
              label="Organization Name"
              placeholder="Enter Organization Name"
              variant="bordered"
            />
            
            <NCInput
              label="Email address"
              type="email"
              placeholder="Enter email"
              variant="bordered"
            />
            
            <NCCheckbox defaultSelected>
              Copy on all Order Complete emails to client
            </NCCheckbox>
            
            <NCInput
              label="Website Address"
              placeholder="Enter website URL"
              variant="bordered"
            />
            
            <NCInput
              label="Phone number"
              placeholder="(201) 555-0123"
              variant="bordered"
            />
            
            <div className="flex justify-end pt-2">
              <NCButton className="bg-lime-200 hover:bg-lime-300 text-gray-800">
                Save Details
              </NCButton>
            </div>
          </NCCardBody>
        </NCCard>

        {/* Sales Tax */}
        <NCCard>
          <NCCardHeader>
            <h3 className="text-lg font-semibold text-foreground">Sales Tax</h3>
          </NCCardHeader>
          <NCCardBody className="space-y-4">
            <p className="text-sm text-default-600">Your sales tax will be applied to all new orders.</p>
            
            <div className="flex items-center gap-2">
              <NCInput
                label="Enter Amount"
                type="number"
                placeholder="0.0000"
                variant="bordered"
                className="flex-1"
              />
              <span className="text-default-600 mt-6">%</span>
            </div>
            
            <div className="flex justify-end pt-2">
              <NCButton className="bg-lime-200 hover:bg-lime-300 text-gray-800">
                Update Sales Tax
              </NCButton>
            </div>
          </NCCardBody>
        </NCCard>

        {/* Welcome Message */}
        <NCCard>
          <NCCardHeader>
            <h3 className="text-lg font-semibold text-foreground">Welcome Message</h3>
          </NCCardHeader>
          <NCCardBody className="space-y-4">
            <p className="text-sm text-default-600">
              This message will be attached to a welcome email sent after a client places their first order with your company.
            </p>
            
            <NCTextarea
              placeholder="e.g. Welcome to North Coast Testing Laboratories, LLC"
              variant="bordered"
              minRows={3}
            />
            
            <div className="flex justify-end pt-2">
              <NCButton className="bg-lime-200 hover:bg-lime-300 text-gray-800">
                Update Welcome Message
              </NCButton>
            </div>
          </NCCardBody>
        </NCCard>

        {/* New Order Message */}
        <NCCard>
          <NCCardHeader>
            <h3 className="text-lg font-semibold text-foreground">New Order Message</h3>
          </NCCardHeader>
          <NCCardBody className="space-y-4">
            <p className="text-sm text-default-600">
              This message will be shown to all clients as a banner when they go to place an order.
            </p>
            
            <NCTextarea
              placeholder="Start typing..."
              variant="bordered"
              minRows={3}
            />
            
            <div className="flex justify-end pt-2">
              <NCButton className="bg-lime-200 hover:bg-lime-300 text-gray-800">
                Update New Order Message
              </NCButton>
            </div>
          </NCCardBody>
        </NCCard>

        {/* Payment Methods */}
        <NCCard>
          <NCCardHeader>
            <h3 className="text-lg font-semibold text-foreground">Payment Methods</h3>
          </NCCardHeader>
          <NCCardBody className="space-y-4">
            <p className="text-sm text-default-600">
              Describe all payment methods available to your clients. Make sure to note which method(s) are preferred.
            </p>
            
            <NCInput
              placeholder="Paypal, Check, Cash on Delivery, etc."
              variant="bordered"
            />
            
            <div className="flex justify-end pt-2">
              <NCButton className="bg-lime-200 hover:bg-lime-300 text-gray-800">
                Update Payment Methods
              </NCButton>
            </div>
          </NCCardBody>
        </NCCard>
      </div>

      {/* Right Column */}
      <div className="space-y-6">
        {/* Regulator Options */}
        <NCCard>
          <NCCardHeader>
            <h3 className="text-lg font-semibold text-foreground">Regulator Options</h3>
          </NCCardHeader>
          <NCCardBody className="space-y-4">
            <NCCheckbox defaultSelected>
              Submit to Regulator by default when completing order
            </NCCheckbox>
            
            <div className="flex justify-end pt-2">
              <NCButton className="bg-lime-200 hover:bg-lime-300 text-gray-800">
                Update Regulator Options
              </NCButton>
            </div>
          </NCCardBody>
        </NCCard>

        {/* Invoice Options */}
        <NCCard>
          <NCCardHeader>
            <h3 className="text-lg font-semibold text-foreground">Invoice Options</h3>
          </NCCardHeader>
          <NCCardBody className="space-y-4">
            <NCCheckbox defaultSelected>
              Show invoices on orders and emails
            </NCCheckbox>
            
            <div className="flex justify-end pt-2">
              <NCButton className="bg-lime-200 hover:bg-lime-300 text-gray-800">
                Update Invoice Options
              </NCButton>
            </div>
          </NCCardBody>
        </NCCard>

        {/* COA Settings */}
        <NCCard>
          <NCCardHeader>
            <h3 className="text-lg font-semibold text-foreground">COA Settings</h3>
          </NCCardHeader>
          <NCCardBody className="space-y-4">
            <NCCheckbox>
              Hide client information on COAs for newly created clients
            </NCCheckbox>
            
            <NCCheckbox>
              Attach the latest COA when submitting to Regulator
            </NCCheckbox>
            
            <div className="flex justify-end pt-2">
              <NCButton className="bg-lime-200 hover:bg-lime-300 text-gray-800">
                Update COA Settings
              </NCButton>
            </div>
          </NCCardBody>
        </NCCard>

        {/* Sample Status Options */}
        <NCCard>
          <NCCardHeader>
            <h3 className="text-lg font-semibold text-foreground">Sample Status Options</h3>
          </NCCardHeader>
          <NCCardBody className="space-y-4">
            <p className="text-sm text-default-600">
              Your default sample status will be applied to all samples on new orders.
            </p>
            
            <div className="overflow-x-auto">
              <table className="w-full border-collapse border border-divider">
                <thead>
                  <tr className="bg-content2">
                    <th className="border border-divider p-2 text-left text-sm font-semibold text-foreground">Name</th>
                    <th className="border border-divider p-2 text-left text-sm font-semibold text-foreground">Active</th>
                    <th className="border border-divider p-2 text-left text-sm font-semibold text-foreground">Default</th>
                  </tr>
                </thead>
                <tbody>
                  {[
                    "Not Started", "Prepped", "In Progress", "Needs Review", "QA Review", 
                    "QC Review", "Reviewed", "Needs Testing", "On Hold", "Hold for Payment"
                  ].map((status, i) => (
                    <tr key={status} className={i > 6 ? "bg-danger-50 dark:bg-danger-900/20" : ""}>
                      <td className="border border-divider p-2 text-sm text-foreground">{status}</td>
                      <td className="border border-divider p-2">
                        <NCCheckbox size="sm" defaultSelected={i < 7} />
                      </td>
                      <td className="border border-divider p-2">
                        <NCCheckbox size="sm" />
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            
            <div className="flex justify-end pt-2">
              <NCButton className="bg-lime-200 hover:bg-lime-300 text-gray-800">
                Update Sample Status Options
              </NCButton>
            </div>
          </NCCardBody>
        </NCCard>
      </div>
    </div>
  );

  const renderLabTabContent = () => {
    switch (activeTab) {
      case 'general':
        return renderGeneralTab();
      case 'menu':
        return <MenuTab />;
      case 'pickup':
        return <PickupTab />;
      case 'addresses':
        return <AddressesTab />;
      case 'team':
        return <TeamTab />;
      case 'licenses':
        return <LicensesTab />;
      case 'export':
        return <ExportTab />;
      case 'regulators':
        return <RegulatorsTab />;
      case 'credentials':
        return <CredentialsTab />;
      default:
        return renderGeneralTab();
    }
  };

  const renderUserTabContent = () => {
    switch (userActiveTab) {
      case 'profile':
        return (
          <div className="grid grid-cols-1 lg:grid-cols-2 gap-8 max-w-none">
            
            {/* Left Column */}
            <div className="space-y-6">
              
              {/* Name Section */}
              <div className="flex justify-between p-10 bg-content1 rounded-2xl shadow-sm border border-divider gap-16 font-sans">
                <div className="left-info">
                  <h2 className="m-0 mb-2 text-2xl text-foreground font-semibold">Name</h2>
                  <p className="m-0 text-base text-default-500 max-w-60">This is how your name will appear to your teams</p>
                </div>

                <div className="flex-1 max-w-lg">
                  <div className="flex items-center gap-5 mb-8">
                    <div className="relative w-25 h-25">
                      <img src="https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D&auto=format&fit=crop&w=100&h=100&q=80" alt="profile" className="w-full h-full object-cover rounded-full" />
                      <label className="absolute bottom-0 right-0 bg-content1 rounded-full p-1.5 cursor-pointer border border-divider text-base hover:bg-content2">
                        <input type="file" accept="image/*" className="hidden" />
                        ✏️
                      </label>
                    </div>

                    <div className="pic-text">
                      <h3 className="m-0 text-lg text-foreground font-medium">Profile picture</h3>
                      <span className="text-sm text-default-400">PNG, JPG up to 1MB</span>
                    </div>
                  </div>

                  <div className="mb-5">
                    <label className="block mb-1.5 text-sm text-foreground font-medium">First name</label>
                    <input 
                      type="text" 
                      placeholder="Enter first name" 
                      className="w-full py-3.5 px-4 text-base rounded-2xl border-0 bg-content2 text-foreground outline-none focus:bg-content1 focus:ring-2 focus:ring-primary"
                    />
                  </div>

                  <div className="mb-5">
                    <label className="block mb-1.5 text-sm text-foreground font-medium">Last name</label>
                    <input 
                      type="text" 
                      placeholder="Enter last name" 
                      className="w-full py-3.5 px-4 text-base rounded-2xl border-0 bg-content2 text-foreground outline-none focus:bg-content1 focus:ring-2 focus:ring-primary"
                    />
                  </div>

                  <button className="mt-5 bg-lime-200 hover:bg-lime-300 border-0 py-3.5 px-7 rounded-2xl text-lg cursor-pointer text-gray-800 font-medium transition-colors">
                    Save Details
                  </button>
                </div>
              </div>

              {/* Notifications Section */}
              <div className="bg-content1 rounded-2xl shadow-sm border border-divider p-10">
                <div className="grid md:grid-cols-2 gap-16 items-start">
                  {/* Left side text */}
                  <div>
                    <h2 className="text-xl font-semibold text-foreground">Notifications</h2>
                    <p className="text-sm text-default-400 mt-1">Choose which notifications to receive to email and SMS</p>
                  </div>

                  {/* Right side options */}
                  <div className="space-y-6">
                    {/* Email Notifications */}
                    <div className="flex items-start justify-between">
                      <div>
                        <h3 className="text-sm font-medium text-foreground">Email Notifications</h3>
                        <p className="text-sm text-default-400">Enable email notifications from labs for this organization</p>
                      </div>
                      <label className="relative inline-flex items-center cursor-pointer mt-1">
                        <input type="checkbox" defaultChecked className="sr-only peer" />
                        <div className="w-11 h-6 bg-default-200 rounded-full peer peer-checked:bg-lime-200 after:content-[''] after:absolute after:top-[3px] after:left-[3px] after:bg-lime-600 after:rounded-full after:h-5 after:w-5 after:transition-all peer-checked:after:translate-x-5"></div>
                      </label>
                    </div>

                    {/* SMS Notifications */}
                    <div className="flex items-start justify-between">
                      <div>
                        <h3 className="text-sm font-medium text-foreground">SMS Notifications</h3>
                        <p className="text-sm text-default-400">Enable SMS notifications for orders</p>
                      </div>
                      <label className="relative inline-flex items-center cursor-pointer mt-1">
                        <input type="checkbox" className="sr-only peer" />
                        <div className="w-11 h-6 bg-default-200 rounded-full peer peer-checked:bg-lime-200 after:content-[''] after:absolute after:top-[3px] after:left-[3px] after:bg-lime-600 after:rounded-full after:h-5 after:w-5 after:transition-all peer-checked:after:translate-x-5"></div>
                      </label>
                    </div>

                    {/* Unavailable Notification Box */}
                    <div className="bg-warning-50 dark:bg-warning/10 border border-warning-200 dark:border-warning/30 rounded-xl p-4">
                      <div className="flex items-start gap-3">
                        <svg xmlns="http://www.w3.org/2000/svg" className="w-5 h-5 text-warning-600 dark:text-warning-400 mt-0.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M7 8h10M7 12h4m1 8a9 9 0 100-18 9 9 0 000 18z" />
                        </svg>
                        <div>
                          <p className="font-medium text-foreground text-sm">SMS Notification Unavailable</p>
                          <p className="text-sm text-default-500 mt-0.5">SMS notifications are currently unavailable due to an issue with our provider</p>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>

            </div>

            {/* Right Column */}
            <div className="space-y-6">
              
              {/* Email Section */}
              <div className="bg-content1 rounded-2xl shadow-sm border border-divider p-10">
                <div className="grid md:grid-cols-2 gap-16 items-start">
                  {/* Left Side */}
                  <div>
                    <h2 className="text-xl font-semibold text-foreground">Email</h2>
                    <p className="text-sm text-default-400 mt-1">This is the email address you use to login to Confident</p>
                  </div>

                  {/* Right Side */}
                  <div className="space-y-6">
                    <div>
                      <label htmlFor="email" className="block text-sm font-medium text-default-600 mb-1">Email address</label>
                      <input 
                        type="email" 
                        id="email" 
                        placeholder="Enter email" 
                        className="w-full rounded-xl bg-content2 border border-divider p-3 text-foreground focus:outline-none focus:ring-2 focus:ring-primary focus:bg-content1"
                      />
                    </div>
                    <button className="bg-lime-100 hover:bg-lime-200 text-gray-800 font-medium rounded-xl px-5 py-2 transition">
                      Save Details
                    </button>
                  </div>
                </div>
              </div>

              {/* Phone Section */}
              <div className="bg-content1 rounded-2xl shadow-sm border border-divider p-10">
                <div className="grid md:grid-cols-2 gap-16 items-start">
                  {/* Left Side */}
                  <div>
                    <h2 className="text-xl font-semibold text-foreground">Phone</h2>
                    <p className="text-sm text-default-400 mt-1">Add your phone number for account security and notifications</p>
                  </div>

                  {/* Right Side */}
                  <div className="space-y-6">
                    <div>
                      <label htmlFor="phone" className="block text-sm font-medium text-default-600 mb-1">Phone number</label>
                      <div className="flex">
                        {/* Country Selector Dropdown */}
                        <div className="relative">
                          <button
                            type="button"
                            onClick={() => setIsDropdownOpen(!isDropdownOpen)}
                            className="flex items-center gap-2 px-3 py-3 bg-content2 border border-divider rounded-l-xl hover:bg-content3 focus:outline-none focus:ring-2 focus:ring-primary focus:bg-content1"
                          >
                            <span className="text-xs font-semibold text-default-600 bg-content3 px-1.5 py-0.5 rounded">{selectedCountry.code}</span>
                            <span className="text-sm font-medium text-foreground">{selectedCountry.dialCode}</span>
                            <ChevronDown className={`w-4 h-4 text-default-500 transition-transform ${isDropdownOpen ? 'rotate-180' : ''}`} />
                          </button>
                          
                          {/* Dropdown Menu */}
                          {isDropdownOpen && (
                            <div className="absolute top-full left-0 mt-1 w-48 bg-content1 border border-divider rounded-xl shadow-lg z-50 max-h-60 overflow-y-auto">
                              {countries.map((country) => (
                                <button
                                  key={country.code}
                                  type="button"
                                  onClick={() => handleCountrySelect(country)}
                                  className="w-full flex items-center gap-3 px-4 py-3 hover:bg-content2 text-left focus:outline-none focus:bg-content2"
                                >
                                  <span className="text-xs font-semibold text-default-600 bg-content2 px-2 py-1 rounded flex-shrink-0 w-10 text-center">
                                    {country.code}
                                  </span>
                                  <span className="flex-1 text-sm text-foreground truncate">{country.name}</span>
                                  <span className="text-sm font-medium text-default-500 flex-shrink-0">{country.dialCode}</span>
                                </button>
                              ))}
                            </div>
                          )}
                        </div>
                        
                        {/* Phone Number Input */}
                        <input 
                          type="tel" 
                          id="phone"
                          value={phoneNumber}
                          onChange={(e) => setPhoneNumber(e.target.value)}
                          placeholder="(555) 123-4567" 
                          className="flex-1 rounded-r-xl bg-content2 border border-l-0 border-divider p-3 text-foreground focus:outline-none focus:ring-2 focus:ring-primary focus:bg-content1"
                        />
                      </div>
                    </div>
                    <button className="bg-lime-100 hover:bg-lime-200 text-gray-800 font-medium rounded-xl px-5 py-2 transition">
                      Save Details
                    </button>
                  </div>
                </div>
              </div>

              {/* Password & Security Section */}
              <div className="bg-content1 rounded-2xl shadow-sm border border-divider p-10">
                <div className="grid md:grid-cols-2 gap-16 items-start">
                  {/* Left Side */}
                  <div>
                    <h2 className="text-xl font-semibold text-foreground">Password & Security</h2>
                    <p className="text-sm text-default-400 mt-1">Update your password to keep your account secure</p>
                  </div>

                  {/* Right Side */}
                  <div className="space-y-6">
                    <div className="space-y-4">
                      <div>
                        <label className="block text-sm font-medium text-default-600 mb-1">Current Password</label>
                        <input 
                          type="password"
                          placeholder="Enter current password"
                          className="w-full rounded-xl bg-content2 border border-divider p-3 text-foreground focus:outline-none focus:ring-2 focus:ring-primary focus:bg-content1"
                        />
                      </div>
                      <div>
                        <label className="block text-sm font-medium text-default-600 mb-1">New Password</label>
                        <input 
                          type="password"
                          placeholder="Enter new password"
                          className="w-full rounded-xl bg-content2 border border-divider p-3 text-foreground focus:outline-none focus:ring-2 focus:ring-primary focus:bg-content1"
                        />
                      </div>
                      <div>
                        <label className="block text-sm font-medium text-default-600 mb-1">Confirm New Password</label>
                        <input 
                          type="password"
                          placeholder="Confirm new password"
                          className="w-full rounded-xl bg-content2 border border-divider p-3 text-foreground focus:outline-none focus:ring-2 focus:ring-primary focus:bg-content1"
                        />
                      </div>
                    </div>
                    <button className="bg-lime-100 hover:bg-lime-200 text-gray-800 font-medium rounded-xl px-5 py-2 transition">
                      Update Password
                    </button>
                  </div>
                </div>
              </div>

            </div>

          </div>
        );
      case 'invites':
        return <InvitesTab />;
      case 'teams':
        return <TeamsTab />;
      default:
        return null;
    }
  };

  const renderUserSettings = () => (
    <>
      {/* Tab Bar Header */}
      <div className="flex bg-content2 p-1.5 rounded-lg w-full mb-8 border border-divider shadow-sm">
        <button 
          className={`flex items-center gap-1.5 px-3 py-1.5 border-0 rounded-md text-sm cursor-pointer transition-all ${
            userActiveTab === 'profile' 
              ? 'bg-content1 text-foreground shadow-sm border border-divider' 
              : 'bg-transparent text-default-600 hover:bg-content3 hover:text-foreground'
          }`}
          onClick={() => setUserActiveTab('profile')}
        >
          <span className={`text-base ${
            userActiveTab === 'profile' ? 'text-foreground' : 'text-default-600'
          }`}>⚙️</span>
          Profile
        </button>
        <button 
          className={`flex items-center gap-1.5 px-3 py-1.5 border-0 rounded-md text-sm cursor-pointer transition-all ${
            userActiveTab === 'invites' 
              ? 'bg-content1 text-foreground shadow-sm border border-divider' 
              : 'bg-transparent text-default-600 hover:bg-content3 hover:text-foreground'
          }`}
          onClick={() => setUserActiveTab('invites')}
        >
          <span className={`text-base ${
            userActiveTab === 'invites' ? 'text-foreground' : 'text-default-600'
          }`}>✉️</span>
          Invites
        </button>
        <button 
          className={`flex items-center gap-1.5 px-3 py-1.5 border-0 rounded-md text-sm cursor-pointer transition-all ${
            userActiveTab === 'teams' 
              ? 'bg-content1 text-foreground shadow-sm border border-divider' 
              : 'bg-transparent text-default-600 hover:bg-content3 hover:text-foreground'
          }`}
          onClick={() => setUserActiveTab('teams')}
        >
          <span className={`text-base ${
            userActiveTab === 'teams' ? 'text-foreground' : 'text-default-600'
          }`}>👥</span>
          Teams
        </button>
      </div>

      {renderUserTabContent()}
    </>
  );

  const renderLabSettings = () => (
    <div className="space-y-6">
      <SettingsTabs activeTab={activeTab} onTabChange={setActiveTab} />
      {renderLabTabContent()}
    </div>
  );

  return (
    <div className="bg-content1 text-foreground min-h-screen">
      {/* Header */}
      <header className="bg-content1 shadow-sm border-b border-divider px-6 py-4">
        <div className="max-w-full mx-auto flex items-center justify-between">
          <div>
            <h1 className="text-2xl font-bold text-foreground">Settings</h1>
            <p className="text-sm text-default-600">Manage your {settingsMode} preferences and settings</p>
          </div>
          
          {/* User/Lab Toggle Switch */}
          <div className="flex items-center gap-4">
            <div className="flex items-center gap-3 bg-content2 p-1 rounded-lg">
              <span className={`text-sm font-medium px-3 py-1 rounded transition-colors ${
                settingsMode === 'user' 
                  ? 'bg-content1 text-foreground shadow-sm' 
                  : 'text-default-600'
              }`}>
                User
              </span>
              <NCSwitch
                size="sm"
                isSelected={settingsMode === 'lab'}
                onValueChange={(isSelected) => setSettingsMode(isSelected ? 'lab' : 'user')}
                color="primary"
              />
              <span className={`text-sm font-medium px-3 py-1 rounded transition-colors ${
                settingsMode === 'lab' 
                  ? 'bg-content1 text-foreground shadow-sm' 
                  : 'text-default-600'
              }`}>
                Lab
              </span>
            </div>
            
            <div className="flex items-center gap-3">
              <button className="px-4 py-2 text-sm text-default-600 bg-content2 rounded-lg hover:bg-content3">
                Cancel
              </button>
              <button className="px-4 py-2 text-sm text-gray-800 bg-lime-200 rounded-lg hover:bg-lime-300 font-medium transition-colors">
                Save Changes
              </button>
            </div>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <div className="max-w-full mx-auto p-6 bg-content1">
        {settingsMode === 'user' ? renderUserSettings() : renderLabSettings()}
      </div>
    </div>
  );
};

export default Settings;