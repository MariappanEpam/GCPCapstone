import { useEffect, useState } from 'react';

type BookingRow = { group: string; bookingCount: number; seatCount: number };
type UtilizationRow = { month: string; usage: number; capacity: number; occupancyPercent: number };
type CancellationRow = { month: string; cancellations: number };
const API = import.meta.env.VITE_API_URL ?? 'http://localhost:5000';

async function report<T>(path: string): Promise<T> {
  const response = await fetch(`${API}${path}`, { headers: { 'X-Role': 'theatre-manager' } });
  if (!response.ok) throw new Error('Unable to load staff reports.');
  return response.json();
}

export function Reports({ visible }: { visible: boolean }) {
  const [bookingRows, setBookingRows] = useState<BookingRow[]>([]);
  const [utilizationRows, setUtilizationRows] = useState<UtilizationRow[]>([]);
  const [cancellationRows, setCancellationRows] = useState<CancellationRow[]>([]);
  const [error, setError] = useState('');

  useEffect(() => {
    if (!visible) return;
    Promise.all([
      report<{ rows: BookingRow[] }>('/api/staff/reports/bookings?groupBy=Date').then(result => setBookingRows(result.rows)),
      report<{ rows: UtilizationRow[] }>('/api/staff/reports/utilization').then(result => setUtilizationRows(result.rows)),
      report<{ rows: CancellationRow[] }>('/api/staff/reports/cancellations').then(result => setCancellationRows(result.rows))
    ]).catch(loadError => setError((loadError as Error).message));
  }, [visible]);

  if (!visible) return null;
  return <section className="staff-panel reports" aria-labelledby="reports-title">
    <div className="panel-head"><div><h2 id="reports-title">Reports</h2><p>Booking activity, utilization, and cancellations</p></div><span className="status">STAFF VIEW</span></div>
    {error && <p className="error" role="alert">{error}</p>}
    <div className="report-grid">
      <ReportTable title="Bookings by date" headers={['Date', 'Bookings', 'Seats']} rows={bookingRows.map(row => [row.group, row.bookingCount, row.seatCount])} />
      <ReportTable title="Monthly utilization" headers={['Month', 'Usage', 'Occupancy']} rows={utilizationRows.map(row => [row.month, row.usage, `${row.occupancyPercent}%`])} />
      <ReportTable title="Cancellation trends" headers={['Month', 'Cancellations']} rows={cancellationRows.map(row => [row.month, row.cancellations])} />
    </div>
  </section>;
}

function ReportTable({ title, headers, rows }: { title: string; headers: string[]; rows: (string | number)[][] }) {
  return <div className="report-table"><h3>{title}</h3><table><thead><tr>{headers.map(header => <th key={header}>{header}</th>)}</tr></thead><tbody>{rows.length === 0 ? <tr><td colSpan={headers.length}>No data in period</td></tr> : rows.map((row, index) => <tr key={`${title}-${index}`}>{row.map((value, cellIndex) => <td key={`${title}-${index}-${cellIndex}`}>{value}</td>)}</tr>)}</tbody></table></div>;
}
