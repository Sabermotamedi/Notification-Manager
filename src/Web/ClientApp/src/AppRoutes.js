import { Counter } from "./components/Counter";
import { FetchData } from "./components/FetchData";
import { Home } from "./components/Home";
import NotificationContentManager from "./components/NotificationContentManager/NotificationContentManager";

const AppRoutes = [
  {
    index: true,
    element: <Home />
  },
  {
    path: '/counter',
    element: <Counter />
  },
  {
    path: '/fetch-data',
    element: <FetchData />
  },
  {
    path: '/notifications',
    element: <NotificationContentManager />
  }
];

export default AppRoutes;
