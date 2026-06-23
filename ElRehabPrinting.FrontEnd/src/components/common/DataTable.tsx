import { EmptyState } from "@/components/common/State";
import { Table, TBody, TD, TH, THead, TR } from "@/components/ui/table";

export type Column<T> = { header: string; cell: (row: T) => React.ReactNode; className?: string };

export function DataTable<T>({ rows, columns, getKey }: { rows: T[]; columns: Column<T>[]; getKey: (row: T) => string | number }) {
  if (!rows.length) return <EmptyState />;
  return (
    <div className="admin-table-wrap">
      <div className="overflow-x-auto">
        <Table>
          <THead>
            <TR>{columns.map((col) => <TH className={col.className} key={col.header}>{col.header}</TH>)}</TR>
          </THead>
          <TBody>
            {rows.map((row) => <TR key={getKey(row)}>{columns.map((col) => <TD className={col.className} key={col.header}>{col.cell(row)}</TD>)}</TR>)}
          </TBody>
        </Table>
      </div>
    </div>
  );
}
