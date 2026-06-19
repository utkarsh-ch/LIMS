import { useSamplesGrid } from './hooks/useSamplesGrid';
import SamplesGrid from './components/SamplesGrid';
import SamplesToolbar from './components/SamplesToolbar';

const Samples = () => {
  const {
    gridRef,
    columnDefs,
    defaultColDef,
    containerStyle,
    gridClassName,
    sideBar,
    onGridReady,
    getRowId,
    handleExport,
    handleRefresh,
    handleToggleFilters,
  } = useSamplesGrid();

  return (
    <div className="flex flex-col h-full overflow-hidden">
      <SamplesToolbar 
        onToggleFilters={handleToggleFilters}
        onRefresh={handleRefresh}
        onExport={handleExport}
      />
      <div className="flex-1 relative overflow-hidden">
        <SamplesGrid
          gridRef={gridRef}
          columnDefs={columnDefs}
          defaultColDef={defaultColDef}
          containerStyle={containerStyle}
          gridClassName={gridClassName}
          sideBar={sideBar}
          onGridReady={onGridReady}
          getRowId={getRowId}
        />
      </div>
    </div>
  );
};

export default Samples;