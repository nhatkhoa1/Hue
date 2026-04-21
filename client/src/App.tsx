import { ConfigProvider, theme } from "antd";
import { AppRouter } from "./routes/AppRouter";

function App() {
  return (
    <ConfigProvider
      theme={{
        algorithm: theme.defaultAlgorithm,
        token: {
          colorPrimary: "#0a6c74",
          colorInfo: "#0a6c74",
          borderRadius: 18,
          fontFamily: '"Be Vietnam Pro", "Segoe UI", sans-serif',
        },
      }}
    >
      <AppRouter />
    </ConfigProvider>
  );
}

export default App;
