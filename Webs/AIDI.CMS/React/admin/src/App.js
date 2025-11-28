import React from "react";
import { Provider } from "react-redux";

import storeRedux from "./reduxs/store";
import RouterComponent from "./router";

import './App.css';

const AppComponent = () => {
  return (
    <Provider store={storeRedux}>
      <RouterComponent />
    </Provider>
  );
}

export default AppComponent;