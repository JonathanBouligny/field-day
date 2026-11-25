import "./App.css";
import FieldDayList from "./FieldDayList";
import { Route, Routes, Link } from "react-router";
import NewFieldDay from "./NewFieldDay";

function App() {
  return (
    <>
      <nav>
        <Link to="/">Field days</Link> | <Link to="/new">New</Link>
      </nav>
      <Routes>
        <Route path="/" element={<FieldDayList></FieldDayList>}></Route>
        <Route path="/new" element={<NewFieldDay></NewFieldDay>}></Route>
      </Routes>
    </>
  );
}

export default App;
