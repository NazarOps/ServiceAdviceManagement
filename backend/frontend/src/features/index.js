import * as creation from './advice/create/CreateAdvice';
import * as overview from './dashboard/AdviceOverview';
import * as inbox from './dashboard/ManagerInbox';
import * as tasks from './dashboard/TechnicianTasks';
import * as metrics from './metrics/Metrics';
import * as assignment from './advice/assignment/AssignAdvice';
import * as reassignment from './advice/assignment/ReassignAdvice';
import * as report from './advice/report/ReportAdvice';
import * as result from './advice/report/ReportView';
import * as close from './advice/close/CloseAdvice';
import * as cancel from './advice/cancel/CancelAdvice';
import * as history from './advice/history/AdviceHistory';
export const pages = [creation, overview, inbox, tasks, metrics].flatMap(
  (feature) => feature.pages || [],
);
export const detailPanels = [
  assignment,
  reassignment,
  tasks,
  report,
  result,
  close,
  cancel,
  history,
].flatMap((feature) => feature.detailPanels || []);
export { AdviceDetail } from './advice/details/AdviceDetail';
