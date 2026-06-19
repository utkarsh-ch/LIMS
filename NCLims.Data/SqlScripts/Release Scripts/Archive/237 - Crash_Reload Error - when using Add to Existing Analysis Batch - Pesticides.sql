-- Change ampersand(&) to 'and' so filtering will work correctly
update Panel
set PanelGroupName = 'Pesticides and Mycotoxins'
where PanelGroupName = 'Pesticides & Mycotoxins'
