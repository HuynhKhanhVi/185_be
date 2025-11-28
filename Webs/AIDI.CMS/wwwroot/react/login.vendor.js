(this["webpackJsonp"] = this["webpackJsonp"] || []).push([["login"],{

/***/ "5ObW":
/*!*****************************************************!*\
  !*** ./React/Components/src/screens/login/login.js ***!
  \*****************************************************/
/*! exports provided: default */
/*! all exports used */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony import */ var _babel_runtime_helpers_classCallCheck__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @babel/runtime/helpers/classCallCheck */ "lwsE");
/* harmony import */ var _babel_runtime_helpers_classCallCheck__WEBPACK_IMPORTED_MODULE_0___default = /*#__PURE__*/__webpack_require__.n(_babel_runtime_helpers_classCallCheck__WEBPACK_IMPORTED_MODULE_0__);
/* harmony import */ var _babel_runtime_helpers_createClass__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @babel/runtime/helpers/createClass */ "W8MJ");
/* harmony import */ var _babel_runtime_helpers_createClass__WEBPACK_IMPORTED_MODULE_1___default = /*#__PURE__*/__webpack_require__.n(_babel_runtime_helpers_createClass__WEBPACK_IMPORTED_MODULE_1__);
/* harmony import */ var _babel_runtime_helpers_assertThisInitialized__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! @babel/runtime/helpers/assertThisInitialized */ "PJYZ");
/* harmony import */ var _babel_runtime_helpers_assertThisInitialized__WEBPACK_IMPORTED_MODULE_2___default = /*#__PURE__*/__webpack_require__.n(_babel_runtime_helpers_assertThisInitialized__WEBPACK_IMPORTED_MODULE_2__);
/* harmony import */ var _babel_runtime_helpers_inherits__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! @babel/runtime/helpers/inherits */ "7W2i");
/* harmony import */ var _babel_runtime_helpers_inherits__WEBPACK_IMPORTED_MODULE_3___default = /*#__PURE__*/__webpack_require__.n(_babel_runtime_helpers_inherits__WEBPACK_IMPORTED_MODULE_3__);
/* harmony import */ var _babel_runtime_helpers_possibleConstructorReturn__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! @babel/runtime/helpers/possibleConstructorReturn */ "a1gu");
/* harmony import */ var _babel_runtime_helpers_possibleConstructorReturn__WEBPACK_IMPORTED_MODULE_4___default = /*#__PURE__*/__webpack_require__.n(_babel_runtime_helpers_possibleConstructorReturn__WEBPACK_IMPORTED_MODULE_4__);
/* harmony import */ var _babel_runtime_helpers_getPrototypeOf__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! @babel/runtime/helpers/getPrototypeOf */ "Nsbk");
/* harmony import */ var _babel_runtime_helpers_getPrototypeOf__WEBPACK_IMPORTED_MODULE_5___default = /*#__PURE__*/__webpack_require__.n(_babel_runtime_helpers_getPrototypeOf__WEBPACK_IMPORTED_MODULE_5__);
/* harmony import */ var _babel_runtime_helpers_defineProperty__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! @babel/runtime/helpers/defineProperty */ "lSNA");
/* harmony import */ var _babel_runtime_helpers_defineProperty__WEBPACK_IMPORTED_MODULE_6___default = /*#__PURE__*/__webpack_require__.n(_babel_runtime_helpers_defineProperty__WEBPACK_IMPORTED_MODULE_6__);
/* harmony import */ var react__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! react */ "cDcd");
/* harmony import */ var react__WEBPACK_IMPORTED_MODULE_7___default = /*#__PURE__*/__webpack_require__.n(react__WEBPACK_IMPORTED_MODULE_7__);
/* harmony import */ var react_router_dom__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(/*! react-router-dom */ "55Ip");
/* harmony import */ var redux_form__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(/*! redux-form */ "wQmL");
/* harmony import */ var _constants_data__WEBPACK_IMPORTED_MODULE_10__ = __webpack_require__(/*! @constants/data */ "BGqC");
/* harmony import */ var _bases_controls__WEBPACK_IMPORTED_MODULE_11__ = __webpack_require__(/*! @bases/controls */ "SKLE");
/* harmony import */ var _utils_services__WEBPACK_IMPORTED_MODULE_12__ = __webpack_require__(/*! ../../utils/services */ "ezpS");
/* harmony import */ var _constants_config__WEBPACK_IMPORTED_MODULE_13__ = __webpack_require__(/*! ../../constants/config */ "aaVX");
/* harmony import */ var _constants_api__WEBPACK_IMPORTED_MODULE_14__ = __webpack_require__(/*! @constants/api */ "wka9");
/* harmony import */ var _bases_commons__WEBPACK_IMPORTED_MODULE_15__ = __webpack_require__(/*! @bases/commons */ "wCD8");
/* harmony import */ var _utils_errorMessageServer_js__WEBPACK_IMPORTED_MODULE_16__ = __webpack_require__(/*! @utils/errorMessageServer.js */ "mbLs");
/* harmony import */ var _styles_screens_login_index_scss__WEBPACK_IMPORTED_MODULE_17__ = __webpack_require__(/*! @styles/screens/login/index.scss */ "sCvG");
/* harmony import */ var _styles_screens_login_index_scss__WEBPACK_IMPORTED_MODULE_17___default = /*#__PURE__*/__webpack_require__.n(_styles_screens_login_index_scss__WEBPACK_IMPORTED_MODULE_17__);
/* harmony import */ var react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__ = __webpack_require__(/*! react/jsx-runtime */ "nKUr");
/* harmony import */ var react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18___default = /*#__PURE__*/__webpack_require__.n(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__);








function ownKeys(object, enumerableOnly) { var keys = Object.keys(object); if (Object.getOwnPropertySymbols) { var symbols = Object.getOwnPropertySymbols(object); enumerableOnly && (symbols = symbols.filter(function (sym) { return Object.getOwnPropertyDescriptor(object, sym).enumerable; })), keys.push.apply(keys, symbols); } return keys; }

function _objectSpread(target) { for (var i = 1; i < arguments.length; i++) { var source = null != arguments[i] ? arguments[i] : {}; i % 2 ? ownKeys(Object(source), !0).forEach(function (key) { _babel_runtime_helpers_defineProperty__WEBPACK_IMPORTED_MODULE_6___default()(target, key, source[key]); }) : Object.getOwnPropertyDescriptors ? Object.defineProperties(target, Object.getOwnPropertyDescriptors(source)) : ownKeys(Object(source)).forEach(function (key) { Object.defineProperty(target, key, Object.getOwnPropertyDescriptor(source, key)); }); } return target; }

function _createSuper(Derived) { var hasNativeReflectConstruct = _isNativeReflectConstruct(); return function _createSuperInternal() { var Super = _babel_runtime_helpers_getPrototypeOf__WEBPACK_IMPORTED_MODULE_5___default()(Derived), result; if (hasNativeReflectConstruct) { var NewTarget = _babel_runtime_helpers_getPrototypeOf__WEBPACK_IMPORTED_MODULE_5___default()(this).constructor; result = Reflect.construct(Super, arguments, NewTarget); } else { result = Super.apply(this, arguments); } return _babel_runtime_helpers_possibleConstructorReturn__WEBPACK_IMPORTED_MODULE_4___default()(this, result); }; }

function _isNativeReflectConstruct() { if (typeof Reflect === "undefined" || !Reflect.construct) return false; if (Reflect.construct.sham) return false; if (typeof Proxy === "function") return true; try { Boolean.prototype.valueOf.call(Reflect.construct(Boolean, [], function () {})); return true; } catch (e) { return false; } }












var required = _bases_commons__WEBPACK_IMPORTED_MODULE_15__[/* validateForm */ "c"].required;



var DEFAUT_MESSAGE_WAITING_FETCH_LOGIN = "Đang tiến hành đăng nhập...";

var LoginScreen = /*#__PURE__*/function (_React$Component) {
  _babel_runtime_helpers_inherits__WEBPACK_IMPORTED_MODULE_3___default()(LoginScreen, _React$Component);

  var _super = _createSuper(LoginScreen);

  function LoginScreen(props) {
    var _this;

    _babel_runtime_helpers_classCallCheck__WEBPACK_IMPORTED_MODULE_0___default()(this, LoginScreen);

    _this = _super.call(this, props);

    _babel_runtime_helpers_defineProperty__WEBPACK_IMPORTED_MODULE_6___default()(_babel_runtime_helpers_assertThisInitialized__WEBPACK_IMPORTED_MODULE_2___default()(_this), "onSubmit", function (data) {
      var username = data.username,
          password = data.password;
      var user = {
        userName: username,
        password: password
      };
      var errors = {};

      if (!password) {
        errors.password = "Bạn chưa nhập mật khẩu";

        _this.refFieldPassword.current.getRenderedComponent().focus();
      }

      if (!username) {
        errors.username = "Bạn chưa nhập tên tài khoản";

        _this.refFieldUsername.current.getRenderedComponent().focus();
      }

      if (Object.keys(errors).length > 0) {
        throw new redux_form__WEBPACK_IMPORTED_MODULE_9__[/* SubmissionError */ "c"](errors);
      }

      _this.setState(function (previousState) {
        return _objectSpread(_objectSpread({}, previousState), {}, {
          isLogging: true,
          messageFetchLogin: DEFAUT_MESSAGE_WAITING_FETCH_LOGIN,
          error: false
        });
      });

      Object(_utils_services__WEBPACK_IMPORTED_MODULE_12__[/* post */ "c"])(_constants_api__WEBPACK_IMPORTED_MODULE_14__[/* loginAPI */ "m"].login, user, _constants_config__WEBPACK_IMPORTED_MODULE_13__[/* API_REQUESTS */ "a"].cmsAPI, {}, {}, null, null).then(function (res) {
        var status = (res.data || {}).status;
        console.log(res);

        if (status == 200) {
          var _data = (res.data || {}).data || {};

          _this.setState(function (previousState) {
            return _objectSpread(_objectSpread({}, previousState), {}, {
              isLogging: false,
              messageFetchLogin: "",
              error: false
            });
          }, function () {
            _this.props.IdentityOperations.login(_data);

            var timeOut = setTimeout(function () {
              _this.props.history.push('/');

              clearTimeout(timeOut);
            }, _constants_config__WEBPACK_IMPORTED_MODULE_13__[/* TIMEOUTS */ "r"].redirectDashboard);
          });
        } else {
          var message = Object(_utils_errorMessageServer_js__WEBPACK_IMPORTED_MODULE_16__[/* getErrorMessageServer */ "a"])(res);

          _this.setState(function (previousState) {
            return _objectSpread(_objectSpread({}, previousState), {}, {
              isLogging: false,
              messageFetchLogin: message || _constants_data__WEBPACK_IMPORTED_MODULE_10__[/* MESSAGE_ERROR_SYSTEM */ "n"],
              error: true
            });
          });
        }
      })["catch"](function (err) {
        var message = Object(_utils_errorMessageServer_js__WEBPACK_IMPORTED_MODULE_16__[/* getErrorMessageServer */ "a"])(err);

        _this.setState(function (previousState) {
          return _objectSpread(_objectSpread({}, previousState), {}, {
            isLogging: false,
            messageFetchLogin: message || _constants_data__WEBPACK_IMPORTED_MODULE_10__[/* MESSAGE_ERROR_SYSTEM */ "n"],
            error: true
          });
        });
      });
    });

    _this.state = {
      isLogging: false,
      messageFetchLogin: null,
      error: false
    };
    _this.refFieldUsername = /*#__PURE__*/Object(react__WEBPACK_IMPORTED_MODULE_7__["createRef"])();
    _this.refFieldPassword = /*#__PURE__*/Object(react__WEBPACK_IMPORTED_MODULE_7__["createRef"])();
    return _this;
  }

  _babel_runtime_helpers_createClass__WEBPACK_IMPORTED_MODULE_1___default()(LoginScreen, [{
    key: "componentDidMount",
    value: function componentDidMount() {
      this.refFieldUsername.current.getRenderedComponent().focus();
    }
  }, {
    key: "render",
    value: function render() {
      var _this$state = this.state,
          isLogging = _this$state.isLogging,
          messageFetchLogin = _this$state.messageFetchLogin,
          error = _this$state.error;
      var handleSubmit = this.props.handleSubmit;
      var colorMessage = error ? {
        cdanger: "cdanger"
      } : {
        csuccess: "csuccess"
      };
      return /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsx"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Block */ "b"], {
        vh100: true,
        vw100: true,
        center: true,
        className: "st--login",
        children: /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsx"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Card */ "e"], {
          bwhite: true,
          className: "st--login--form--box",
          children: /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsxs"])(redux_form__WEBPACK_IMPORTED_MODULE_9__[/* Form */ "b"], {
            onSubmit: handleSubmit(this.onSubmit),
            className: "st--login--form",
            children: [/*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsxs"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Box */ "c"], {
              w100: true,
              children: [/*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsx"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Title */ "z"], {
                upper: true,
                cprimary: true,
                h5: true,
                title: "\u0110\u0103ng nh\u1EADp h\u1EC7 th\u1ED1ng AI\u0110I CMS",
                alignCenter: true
              }), /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsx"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Title */ "z"], {
                h7: true,
                cdanger: true,
                title: "( \u0110\u0103ng nh\u1EADp b\u1EB1ng t\u1EA3i kho\u1EA3n qu\u1EA3n tr\u1ECB vi\xEAn )",
                alignCenter: true
              })]
            }), /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsxs"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Box */ "c"], {
              w100: true,
              children: [/*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsxs"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Box */ "c"], {
                ratioLeft: 0,
                ratioRight: 0,
                children: [/*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsx"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Label */ "l"], {
                  title: "T\xEAn t\xE0i kho\u1EA3n"
                }), /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsx"])(redux_form__WEBPACK_IMPORTED_MODULE_9__[/* Field */ "a"], {
                  name: "username",
                  component: _bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Input */ "k"],
                  className: "w100",
                  classNameContainer: "w100",
                  ref: this.refFieldUsername,
                  forwardRef: true,
                  placeholder: "T\xEAn t\xE0i kho\u1EA3n...",
                  required: true,
                  validate: required
                })]
              }), /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsxs"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Box */ "c"], {
                ratioLeft: 0,
                ratioRight: 0,
                children: [/*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsx"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Label */ "l"], {
                  title: "M\u1EADt kh\u1EA9u"
                }), /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsx"])(redux_form__WEBPACK_IMPORTED_MODULE_9__[/* Field */ "a"], {
                  name: "password",
                  type: "password",
                  component: _bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Input */ "k"],
                  className: "w100",
                  classNameContainer: "w100",
                  ref: this.refFieldPassword,
                  forwardRef: true,
                  placeholder: "M\u1EADt kh\u1EA9u...",
                  required: true,
                  validate: required
                })]
              }), /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsx"])(react_router_dom__WEBPACK_IMPORTED_MODULE_8__[/* Link */ "b"], {
                to: "/forgotPassword",
                className: "st--login--form--forgotpassword",
                children: /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsx"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Text */ "x"], {
                  cdanger: true,
                  title: "Qu\xEAn m\u1EADt kh\u1EA9u ?",
                  className: "st--login--form--forgotpassword--text"
                })
              })]
            }), /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsxs"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Box */ "c"], {
              w100: true,
              children: [/*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsxs"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Box */ "c"], {
                ratioLeft: 0,
                ratioRight: 0,
                alignCenter: true,
                children: [isLogging && /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsx"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Spinner */ "t"], {}), messageFetchLogin && /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsx"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Text */ "x"], _objectSpread(_objectSpread({
                  block: true,
                  alignCenter: true
                }, colorMessage), {}, {
                  title: messageFetchLogin
                }))]
              }), !isLogging && /*#__PURE__*/Object(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_18__["jsx"])(_bases_controls__WEBPACK_IMPORTED_MODULE_11__[/* Button */ "d"], {
                type: "submit",
                cwhite: true,
                bprimary: true,
                title: "\u0110\u0103ng nh\u1EADp",
                w100: true
              })]
            })]
          })
        })
      });
    }
  }]);

  return LoginScreen;
}(react__WEBPACK_IMPORTED_MODULE_7___default.a.Component);

/* harmony default export */ __webpack_exports__["default"] = (Object(redux_form__WEBPACK_IMPORTED_MODULE_9__[/* reduxForm */ "f"])({
  form: "login"
})(LoginScreen));

/***/ }),

/***/ "sCvG":
/*!**************************************************************!*\
  !*** ./React/Components/src/styles/screens/login/index.scss ***!
  \**************************************************************/
/*! no static exports found */
/***/ (function(module, exports) {

// removed by extract-text-webpack-plugin
module.exports = {"primaryColor":"#fbbc05","secondaryColor":"#a30014","dangerColor":"#ff6b6b","blueColor":"#169bd5","greenColor":"#fef1c9","labelColor":"rgba(108, 87, 111, 0.9)","inputColor":"rgba(87, 96, 111, 0.9)","baseColor":"rgba(87, 96, 111, 0.9)","titleColor":"rgba(87, 96, 111, 0.9)","contentColor":"rgba(87, 96, 111, 0.9)","nameColor":"rgba(87, 96, 111, 0.9)","descriptionColor":"rgba(87, 96, 111, 0.9)","blackColor":"black","whiteColor":"white","baseSize":"12px","titleSize":"14px","contentSize":"12px","nameSize":"12px","descriptionSize":"12px","labelSize":"12px","inputSize":"12px","borderSquareSize":"0","borderRoundedSize":"0.4rem","borderCircleSize":"2rem","iconSize":"12px","boldSize":"600","thinSize":"500","borderSize":"0.25rem","marginSmallSize":"0.4rem","paddingSmallSize":"0.4rem","marginMediumSize":"0.6rem","paddingMediumSize":"0.6rem","marginLargeSize":"0.8rem","paddingLargeSize":"0.8rem","specialFont":"Arial, Helvetica, sans-serif","baseFont":"Arial, Helvetica, sans-serif","baseTransition":"all 0.15s ease-out","baseBoxShadow":"1px 1px 3px rgba(0, 0, 0, 0.2)"};

/***/ })

}]);
//# sourceMappingURL=data:application/json;charset=utf-8;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIndlYnBhY2s6Ly8vLi9SZWFjdC9Db21wb25lbnRzL3NyYy9zY3JlZW5zL2xvZ2luL2xvZ2luLmpzIiwid2VicGFjazovLy8uL1JlYWN0L0NvbXBvbmVudHMvc3JjL3N0eWxlcy9zY3JlZW5zL2xvZ2luL2luZGV4LnNjc3MiXSwibmFtZXMiOlsicmVxdWlyZWQiLCJ2YWxpZGF0ZUZvcm0iLCJERUZBVVRfTUVTU0FHRV9XQUlUSU5HX0ZFVENIX0xPR0lOIiwiTG9naW5TY3JlZW4iLCJwcm9wcyIsImRhdGEiLCJ1c2VybmFtZSIsInBhc3N3b3JkIiwidXNlciIsInVzZXJOYW1lIiwiZXJyb3JzIiwicmVmRmllbGRQYXNzd29yZCIsImN1cnJlbnQiLCJnZXRSZW5kZXJlZENvbXBvbmVudCIsImZvY3VzIiwicmVmRmllbGRVc2VybmFtZSIsIk9iamVjdCIsImtleXMiLCJsZW5ndGgiLCJTdWJtaXNzaW9uRXJyb3IiLCJzZXRTdGF0ZSIsInByZXZpb3VzU3RhdGUiLCJpc0xvZ2dpbmciLCJtZXNzYWdlRmV0Y2hMb2dpbiIsImVycm9yIiwicG9zdCIsImxvZ2luQVBJIiwibG9naW4iLCJBUElfUkVRVUVTVFMiLCJjbXNBUEkiLCJ0aGVuIiwicmVzIiwic3RhdHVzIiwiY29uc29sZSIsImxvZyIsIklkZW50aXR5T3BlcmF0aW9ucyIsInRpbWVPdXQiLCJzZXRUaW1lb3V0IiwiaGlzdG9yeSIsInB1c2giLCJjbGVhclRpbWVvdXQiLCJUSU1FT1VUUyIsInJlZGlyZWN0RGFzaGJvYXJkIiwibWVzc2FnZSIsImdldEVycm9yTWVzc2FnZVNlcnZlciIsIk1FU1NBR0VfRVJST1JfU1lTVEVNIiwiZXJyIiwic3RhdGUiLCJjcmVhdGVSZWYiLCJoYW5kbGVTdWJtaXQiLCJjb2xvck1lc3NhZ2UiLCJjZGFuZ2VyIiwiY3N1Y2Nlc3MiLCJvblN1Ym1pdCIsIklucHV0IiwiUmVhY3QiLCJDb21wb25lbnQiLCJyZWR1eEZvcm0iLCJmb3JtIl0sIm1hcHBpbmdzIjoiOzs7Ozs7Ozs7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c0JBQU0sTUFGVjtBQUdJLHdCQUFRLE1BSFo7QUFJSSxxQkFBSyxFQUFDLDBCQUpWO0FBS0ksb0JBQUk7QUFMUixnQkFiUjtBQUFBLGNBNURKO0FBQUE7QUFESjtBQURKLFFBREo7QUF5Rkg7Ozs7RUE3TXFCaUMsNENBQUssQ0FBQ0MsUzs7QUFnTmpCQyxtSUFBUyxDQUFDO0FBQ3JCQyxNQUFJLEVBQUU7QUFEZSxDQUFELENBQVQsQ0FFWnZELFdBRlksQ0FBZixFOzs7Ozs7Ozs7OztBQy9PQTtBQUNBLGtCQUFrQiw4aUMiLCJmaWxlIjoibG9naW4udmVuZG9yLmpzIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IFJlYWN0LCB7IGNyZWF0ZVJlZiB9IGZyb20gXCJyZWFjdFwiO1xyXG5pbXBvcnQgeyBMaW5rIH0gZnJvbSBcInJlYWN0LXJvdXRlci1kb21cIjtcclxuaW1wb3J0IHsgRm9ybSwgRmllbGQsIHJlZHV4Rm9ybSwgU3VibWlzc2lvbkVycm9yIH0gZnJvbSBcInJlZHV4LWZvcm1cIjtcclxuXHJcbmltcG9ydCB7IE1FU1NBR0VfRVJST1JfU1lTVEVNIH0gZnJvbSBcIkBjb25zdGFudHMvZGF0YVwiO1xyXG5pbXBvcnQge1xyXG4gICAgSW5wdXQsXHJcbiAgICBMYWJlbCxcclxuICAgIFRpdGxlLFxyXG4gICAgQnV0dG9uLFxyXG4gICAgVGV4dCxcclxuICAgIFNwaW5uZXIsXHJcbiAgICBCb3gsXHJcbiAgICBMaW5rIGFzIExpbmtDb250cm9sLFxyXG4gICAgQmxvY2ssXHJcbiAgICBDYXJkLFxyXG59IGZyb20gXCJAYmFzZXMvY29udHJvbHNcIjtcclxuXHJcbmltcG9ydCB7IHBvc3QgfSBmcm9tIFwiLi4vLi4vdXRpbHMvc2VydmljZXNcIjtcclxuaW1wb3J0IHsgS0VZX0NVUlJFTlRfVVNFUiwgS0VZX1RPS0VOIH0gZnJvbSBcIi4uLy4uL2NvbnN0YW50cy9jb25maWdcIjtcclxuaW1wb3J0IHsgbG9naW5BUEkgfSBmcm9tIFwiQGNvbnN0YW50cy9hcGlcIjtcclxuaW1wb3J0IHsgdmFsaWRhdGVGb3JtIH0gZnJvbSAnQGJhc2VzL2NvbW1vbnMnO1xyXG5pbXBvcnQgeyBBUElfUkVRVUVTVFMsIFRJTUVPVVRTIH0gZnJvbSBcIkBjb25zdGFudHMvY29uZmlnXCI7XHJcbmltcG9ydCB7IGdldEVycm9yTWVzc2FnZVNlcnZlciB9IGZyb20gJ0B1dGlscy9lcnJvck1lc3NhZ2VTZXJ2ZXIuanMnO1xyXG5cclxuY29uc3QgeyByZXF1aXJlZCB9ID0gdmFsaWRhdGVGb3JtO1xyXG5cclxuaW1wb3J0IFwiQHN0eWxlcy9zY3JlZW5zL2xvZ2luL2luZGV4LnNjc3NcIjtcclxuXHJcbmNvbnN0IERFRkFVVF9NRVNTQUdFX1dBSVRJTkdfRkVUQ0hfTE9HSU4gPSBcIsSQYW5nIHRp4bq/biBow6BuaCDEkcSDbmcgbmjhuq1wLi4uXCI7XHJcblxyXG5jbGFzcyBMb2dpblNjcmVlbiBleHRlbmRzIFJlYWN0LkNvbXBvbmVudCB7XHJcbiAgICBjb25zdHJ1Y3Rvcihwcm9wcykge1xyXG4gICAgICAgIHN1cGVyKHByb3BzKTtcclxuXHJcbiAgICAgICAgdGhpcy5zdGF0ZSA9IHtcclxuICAgICAgICAgICAgaXNMb2dnaW5nOiBmYWxzZSxcclxuICAgICAgICAgICAgbWVzc2FnZUZldGNoTG9naW46IG51bGwsXHJcbiAgICAgICAgICAgIGVycm9yOiBmYWxzZSxcclxuICAgICAgICB9O1xyXG5cclxuICAgICAgICB0aGlzLnJlZkZpZWxkVXNlcm5hbWUgPSBjcmVhdGVSZWYoKTtcclxuICAgICAgICB0aGlzLnJlZkZpZWxkUGFzc3dvcmQgPSBjcmVhdGVSZWYoKTtcclxuICAgIH1cclxuXHJcbiAgICBjb21wb25lbnREaWRNb3VudCgpIHtcclxuICAgICAgICB0aGlzLnJlZkZpZWxkVXNlcm5hbWUuY3VycmVudC5nZXRSZW5kZXJlZENvbXBvbmVudCgpLmZvY3VzKCk7XHJcbiAgICB9XHJcblxyXG4gICAgb25TdWJtaXQgPSAoZGF0YSkgPT4ge1xyXG4gICAgICAgIGNvbnN0IHsgdXNlcm5hbWUsIHBhc3N3b3JkIH0gPSBkYXRhO1xyXG5cclxuICAgICAgICBjb25zdCB1c2VyID0ge1xyXG4gICAgICAgICAgICB1c2VyTmFtZTogdXNlcm5hbWUsXHJcbiAgICAgICAgICAgIHBhc3N3b3JkOiBwYXNzd29yZCxcclxuICAgICAgICB9O1xyXG5cclxuICAgICAgICBjb25zdCBlcnJvcnMgPSB7fTtcclxuXHJcbiAgICAgICAgaWYgKCFwYXNzd29yZCkge1xyXG4gICAgICAgICAgICBlcnJvcnMucGFzc3dvcmQgPSBcIkLhuqFuIGNoxrBhIG5o4bqtcCBt4bqtdCBraOG6qXVcIjtcclxuXHJcbiAgICAgICAgICAgIHRoaXMucmVmRmllbGRQYXNzd29yZC5jdXJyZW50LmdldFJlbmRlcmVkQ29tcG9uZW50KCkuZm9jdXMoKTtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGlmICghdXNlcm5hbWUpIHtcclxuICAgICAgICAgICAgZXJyb3JzLnVzZXJuYW1lID0gXCJC4bqhbiBjaMawYSBuaOG6rXAgdMOqbiB0w6BpIGtob+G6o25cIjtcclxuXHJcbiAgICAgICAgICAgIHRoaXMucmVmRmllbGRVc2VybmFtZS5jdXJyZW50LmdldFJlbmRlcmVkQ29tcG9uZW50KCkuZm9jdXMoKTtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGlmIChPYmplY3Qua2V5cyhlcnJvcnMpLmxlbmd0aCA+IDApIHtcclxuICAgICAgICAgICAgdGhyb3cgbmV3IFN1Ym1pc3Npb25FcnJvcihlcnJvcnMpO1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgdGhpcy5zZXRTdGF0ZSgocHJldmlvdXNTdGF0ZSkgPT4ge1xyXG4gICAgICAgICAgICByZXR1cm4ge1xyXG4gICAgICAgICAgICAgICAgLi4ucHJldmlvdXNTdGF0ZSxcclxuICAgICAgICAgICAgICAgIGlzTG9nZ2luZzogdHJ1ZSxcclxuICAgICAgICAgICAgICAgIG1lc3NhZ2VGZXRjaExvZ2luOiBERUZBVVRfTUVTU0FHRV9XQUlUSU5HX0ZFVENIX0xPR0lOLFxyXG4gICAgICAgICAgICAgICAgZXJyb3I6IGZhbHNlLFxyXG4gICAgICAgICAgICB9O1xyXG4gICAgICAgIH0pO1xyXG5cclxuICAgICAgICBwb3N0KGxvZ2luQVBJLmxvZ2luLCB1c2VyLCBBUElfUkVRVUVTVFMuY21zQVBJLCB7fSwge30sIG51bGwsIG51bGwpXHJcbiAgICAgICAgICAgIC50aGVuKChyZXMpID0+IHtcclxuICAgICAgICAgICAgICAgIGNvbnN0IHN0YXR1cyA9IChyZXMuZGF0YSB8fCB7fSkuc3RhdHVzO1xyXG5cclxuICAgICAgICAgICAgICAgIGNvbnNvbGUubG9nKHJlcyk7XHJcblxyXG4gICAgICAgICAgICAgICAgaWYgKHN0YXR1cyA9PSAyMDApIHtcclxuICAgICAgICAgICAgICAgICAgICBjb25zdCBkYXRhID0gKChyZXMuZGF0YSB8fCB7fSkuZGF0YSB8fCB7fSk7XHJcblxyXG4gICAgICAgICAgICAgICAgICAgIHRoaXMuc2V0U3RhdGUoXHJcbiAgICAgICAgICAgICAgICAgICAgICAgIChwcmV2aW91c1N0YXRlKSA9PiB7XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICByZXR1cm4ge1xyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIC4uLnByZXZpb3VzU3RhdGUsXHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgaXNMb2dnaW5nOiBmYWxzZSxcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICBtZXNzYWdlRmV0Y2hMb2dpbjogXCJcIixcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICBlcnJvcjogZmFsc2UsXHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICAgICAgICAgICAgICB9LFxyXG4gICAgICAgICAgICAgICAgICAgICAgICAoKSA9PiB7XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICB0aGlzLnByb3BzLklkZW50aXR5T3BlcmF0aW9ucy5sb2dpbihkYXRhKTtcclxuXHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICBjb25zdCB0aW1lT3V0ID0gc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgdGhpcy5wcm9wcy5oaXN0b3J5LnB1c2goJy8nKTtcclxuXHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgY2xlYXJUaW1lb3V0KHRpbWVPdXQpO1xyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgfSwgVElNRU9VVFMucmVkaXJlY3REYXNoYm9hcmQpO1xyXG4gICAgICAgICAgICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgICAgICAgKTtcclxuICAgICAgICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgICAgICAgICAgY29uc3QgbWVzc2FnZSA9IGdldEVycm9yTWVzc2FnZVNlcnZlcihyZXMpO1xyXG5cclxuICAgICAgICAgICAgICAgICAgICB0aGlzLnNldFN0YXRlKChwcmV2aW91c1N0YXRlKSA9PiB7XHJcbiAgICAgICAgICAgICAgICAgICAgICAgIHJldHVybiB7XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAuLi5wcmV2aW91c1N0YXRlLFxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgaXNMb2dnaW5nOiBmYWxzZSxcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgIG1lc3NhZ2VGZXRjaExvZ2luOiBtZXNzYWdlIHx8IE1FU1NBR0VfRVJST1JfU1lTVEVNLFxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgZXJyb3I6IHRydWUsXHJcbiAgICAgICAgICAgICAgICAgICAgICAgIH07XHJcbiAgICAgICAgICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH0pXHJcbiAgICAgICAgICAgIC5jYXRjaCgoZXJyKSA9PiB7XHJcbiAgICAgICAgICAgICAgICBjb25zdCBtZXNzYWdlID0gZ2V0RXJyb3JNZXNzYWdlU2VydmVyKGVycik7XHJcblxyXG4gICAgICAgICAgICAgICAgdGhpcy5zZXRTdGF0ZSgocHJldmlvdXNTdGF0ZSkgPT4ge1xyXG4gICAgICAgICAgICAgICAgICAgIHJldHVybiB7XHJcbiAgICAgICAgICAgICAgICAgICAgICAgIC4uLnByZXZpb3VzU3RhdGUsXHJcbiAgICAgICAgICAgICAgICAgICAgICAgIGlzTG9nZ2luZzogZmFsc2UsXHJcbiAgICAgICAgICAgICAgICAgICAgICAgIG1lc3NhZ2VGZXRjaExvZ2luOiBtZXNzYWdlIHx8IE1FU1NBR0VfRVJST1JfU1lTVEVNLFxyXG4gICAgICAgICAgICAgICAgICAgICAgICBlcnJvcjogdHJ1ZSxcclxuICAgICAgICAgICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgIH0pO1xyXG4gICAgfTtcclxuXHJcbiAgICByZW5kZXIoKSB7XHJcbiAgICAgICAgY29uc3QgeyBpc0xvZ2dpbmcsIG1lc3NhZ2VGZXRjaExvZ2luLCBlcnJvciB9ID0gdGhpcy5zdGF0ZTtcclxuICAgICAgICBjb25zdCB7IGhhbmRsZVN1Ym1pdCB9ID0gdGhpcy5wcm9wcztcclxuXHJcbiAgICAgICAgY29uc3QgY29sb3JNZXNzYWdlID0gZXJyb3JcclxuICAgICAgICAgICAgPyB7IGNkYW5nZXI6IFwiY2RhbmdlclwiIH1cclxuICAgICAgICAgICAgOiB7IGNzdWNjZXNzOiBcImNzdWNjZXNzXCIgfTtcclxuXHJcbiAgICAgICAgcmV0dXJuIChcclxuICAgICAgICAgICAgPEJsb2NrIHZoMTAwIHZ3MTAwIGNlbnRlciBjbGFzc05hbWU9XCJzdC0tbG9naW5cIj5cclxuICAgICAgICAgICAgICAgIDxDYXJkIGJ3aGl0ZSBjbGFzc05hbWU9XCJzdC0tbG9naW4tLWZvcm0tLWJveFwiPlxyXG4gICAgICAgICAgICAgICAgICAgIDxGb3JtXHJcbiAgICAgICAgICAgICAgICAgICAgICAgIG9uU3VibWl0PXtoYW5kbGVTdWJtaXQodGhpcy5vblN1Ym1pdCl9XHJcbiAgICAgICAgICAgICAgICAgICAgICAgIGNsYXNzTmFtZT1cInN0LS1sb2dpbi0tZm9ybVwiXHJcbiAgICAgICAgICAgICAgICAgICAgPlxyXG4gICAgICAgICAgICAgICAgICAgICAgICA8Qm94IHcxMDA+XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICA8VGl0bGVcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICB1cHBlclxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIGNwcmltYXJ5XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgaDVcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICB0aXRsZT1cIsSQxINuZyBuaOG6rXAgaOG7hyB0aOG7kW5nIEFJxJBJIENNU1wiXHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgYWxpZ25DZW50ZXJcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgIC8+XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICA8VGl0bGVcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICBoN1xyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIGNkYW5nZXJcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICB0aXRsZT1cIiggxJDEg25nIG5o4bqtcCBi4bqxbmcgdOG6o2kga2hv4bqjbiBxdeG6o24gdHLhu4sgdmnDqm4gKVwiXHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgYWxpZ25DZW50ZXJcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgIC8+XHJcbiAgICAgICAgICAgICAgICAgICAgICAgIDwvQm94PlxyXG4gICAgICAgICAgICAgICAgICAgICAgICA8Qm94IHcxMDA+XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICA8Qm94IHJhdGlvTGVmdD17MH0gcmF0aW9SaWdodD17MH0+XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgPExhYmVsIHRpdGxlPVwiVMOqbiB0w6BpIGtob+G6o25cIiAvPlxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIDxGaWVsZFxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICBuYW1lPVwidXNlcm5hbWVcIlxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICBjb21wb25lbnQ9e0lucHV0fVxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICBjbGFzc05hbWU9XCJ3MTAwXCJcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgY2xhc3NOYW1lQ29udGFpbmVyPVwidzEwMFwiXHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIHJlZj17dGhpcy5yZWZGaWVsZFVzZXJuYW1lfVxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICBmb3J3YXJkUmVmPXt0cnVlfVxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICBwbGFjZWhvbGRlcj1cIlTDqm4gdMOgaSBraG/huqNuLi4uXCJcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgcmVxdWlyZWQ9e3RydWV9XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIHZhbGlkYXRlPXtyZXF1aXJlZH1cclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAvPlxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgPC9Cb3g+XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICA8Qm94IHJhdGlvTGVmdD17MH0gcmF0aW9SaWdodD17MH0+XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgPExhYmVsIHRpdGxlPVwiTeG6rXQga2jhuql1XCIgLz5cclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICA8RmllbGRcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgbmFtZT1cInBhc3N3b3JkXCJcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgdHlwZT1cInBhc3N3b3JkXCJcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgY29tcG9uZW50PXtJbnB1dH1cclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgY2xhc3NOYW1lPVwidzEwMFwiXHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIGNsYXNzTmFtZUNvbnRhaW5lcj1cIncxMDBcIlxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICByZWY9e3RoaXMucmVmRmllbGRQYXNzd29yZH1cclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgZm9yd2FyZFJlZj17dHJ1ZX1cclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgcGxhY2Vob2xkZXI9XCJN4bqtdCBraOG6qXUuLi5cIlxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICByZXF1aXJlZD17dHJ1ZX1cclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgdmFsaWRhdGU9e3JlcXVpcmVkfVxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIC8+XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICA8L0JveD5cclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgIDxMaW5rXHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgdG89XCIvZm9yZ290UGFzc3dvcmRcIlxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIGNsYXNzTmFtZT1cInN0LS1sb2dpbi0tZm9ybS0tZm9yZ290cGFzc3dvcmRcIlxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgPlxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIDxUZXh0XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIGNkYW5nZXJcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgdGl0bGU9XCJRdcOqbiBt4bqtdCBraOG6qXUgP1wiXHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIGNsYXNzTmFtZT1cInN0LS1sb2dpbi0tZm9ybS0tZm9yZ290cGFzc3dvcmQtLXRleHRcIlxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIC8+XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICA8L0xpbms+XHJcbiAgICAgICAgICAgICAgICAgICAgICAgIDwvQm94PlxyXG4gICAgICAgICAgICAgICAgICAgICAgICA8Qm94IHcxMDA+XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICA8Qm94IHJhdGlvTGVmdD17MH0gcmF0aW9SaWdodD17MH0gYWxpZ25DZW50ZXI+XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAge2lzTG9nZ2luZyAmJiA8U3Bpbm5lciAvPn1cclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICB7bWVzc2FnZUZldGNoTG9naW4gJiYgKFxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICA8VGV4dFxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgYmxvY2tcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIGFsaWduQ2VudGVyXHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICB7Li4uY29sb3JNZXNzYWdlfVxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgdGl0bGU9e21lc3NhZ2VGZXRjaExvZ2lufVxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAvPlxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICl9XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICA8L0JveD5cclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgIHshaXNMb2dnaW5nICYmIChcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICA8QnV0dG9uXHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIHR5cGU9XCJzdWJtaXRcIlxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICBjd2hpdGVcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgYnByaW1hcnlcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgdGl0bGU9XCLEkMSDbmcgbmjhuq1wXCJcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgdzEwMFxyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIC8+XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICApfVxyXG4gICAgICAgICAgICAgICAgICAgICAgICA8L0JveD5cclxuICAgICAgICAgICAgICAgICAgICA8L0Zvcm0+XHJcbiAgICAgICAgICAgICAgICA8L0NhcmQ+XHJcbiAgICAgICAgICAgIDwvQmxvY2s+XHJcbiAgICAgICAgKTtcclxuICAgIH1cclxufVxyXG5cclxuZXhwb3J0IGRlZmF1bHQgcmVkdXhGb3JtKHtcclxuICAgIGZvcm06IFwibG9naW5cIixcclxufSkoTG9naW5TY3JlZW4pO1xyXG4iLCIvLyByZW1vdmVkIGJ5IGV4dHJhY3QtdGV4dC13ZWJwYWNrLXBsdWdpblxubW9kdWxlLmV4cG9ydHMgPSB7XCJwcmltYXJ5Q29sb3JcIjpcIiNmYmJjMDVcIixcInNlY29uZGFyeUNvbG9yXCI6XCIjYTMwMDE0XCIsXCJkYW5nZXJDb2xvclwiOlwiI2ZmNmI2YlwiLFwiYmx1ZUNvbG9yXCI6XCIjMTY5YmQ1XCIsXCJncmVlbkNvbG9yXCI6XCIjZmVmMWM5XCIsXCJsYWJlbENvbG9yXCI6XCJyZ2JhKDEwOCwgODcsIDExMSwgMC45KVwiLFwiaW5wdXRDb2xvclwiOlwicmdiYSg4NywgOTYsIDExMSwgMC45KVwiLFwiYmFzZUNvbG9yXCI6XCJyZ2JhKDg3LCA5NiwgMTExLCAwLjkpXCIsXCJ0aXRsZUNvbG9yXCI6XCJyZ2JhKDg3LCA5NiwgMTExLCAwLjkpXCIsXCJjb250ZW50Q29sb3JcIjpcInJnYmEoODcsIDk2LCAxMTEsIDAuOSlcIixcIm5hbWVDb2xvclwiOlwicmdiYSg4NywgOTYsIDExMSwgMC45KVwiLFwiZGVzY3JpcHRpb25Db2xvclwiOlwicmdiYSg4NywgOTYsIDExMSwgMC45KVwiLFwiYmxhY2tDb2xvclwiOlwiYmxhY2tcIixcIndoaXRlQ29sb3JcIjpcIndoaXRlXCIsXCJiYXNlU2l6ZVwiOlwiMTJweFwiLFwidGl0bGVTaXplXCI6XCIxNHB4XCIsXCJjb250ZW50U2l6ZVwiOlwiMTJweFwiLFwibmFtZVNpemVcIjpcIjEycHhcIixcImRlc2NyaXB0aW9uU2l6ZVwiOlwiMTJweFwiLFwibGFiZWxTaXplXCI6XCIxMnB4XCIsXCJpbnB1dFNpemVcIjpcIjEycHhcIixcImJvcmRlclNxdWFyZVNpemVcIjpcIjBcIixcImJvcmRlclJvdW5kZWRTaXplXCI6XCIwLjRyZW1cIixcImJvcmRlckNpcmNsZVNpemVcIjpcIjJyZW1cIixcImljb25TaXplXCI6XCIxMnB4XCIsXCJib2xkU2l6ZVwiOlwiNjAwXCIsXCJ0aGluU2l6ZVwiOlwiNTAwXCIsXCJib3JkZXJTaXplXCI6XCIwLjI1cmVtXCIsXCJtYXJnaW5TbWFsbFNpemVcIjpcIjAuNHJlbVwiLFwicGFkZGluZ1NtYWxsU2l6ZVwiOlwiMC40cmVtXCIsXCJtYXJnaW5NZWRpdW1TaXplXCI6XCIwLjZyZW1cIixcInBhZGRpbmdNZWRpdW1TaXplXCI6XCIwLjZyZW1cIixcIm1hcmdpbkxhcmdlU2l6ZVwiOlwiMC44cmVtXCIsXCJwYWRkaW5nTGFyZ2VTaXplXCI6XCIwLjhyZW1cIixcInNwZWNpYWxGb250XCI6XCJBcmlhbCwgSGVsdmV0aWNhLCBzYW5zLXNlcmlmXCIsXCJiYXNlRm9udFwiOlwiQXJpYWwsIEhlbHZldGljYSwgc2Fucy1zZXJpZlwiLFwiYmFzZVRyYW5zaXRpb25cIjpcImFsbCAwLjE1cyBlYXNlLW91dFwiLFwiYmFzZUJveFNoYWRvd1wiOlwiMXB4IDFweCAzcHggcmdiYSgwLCAwLCAwLCAwLjIpXCJ9OyJdLCJzb3VyY2VSb290IjoiIn0=