import { combineReducers } from 'redux';
import { reducer as formReducer } from 'redux-form';

import * as typeReducer from './typeReducer';

export default combineReducers({
    form: formReducer,
});