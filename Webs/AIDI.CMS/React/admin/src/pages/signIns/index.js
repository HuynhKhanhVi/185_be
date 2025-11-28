import React, { Component } from 'react';

import './index.css';

class SignInPage extends Component {
    render() {
        return (
            <div className="sign-in-page">
                <div className="sign-in-page-header">
                    <h3 className="sign-in-page-header-title">Quản lý truyện</h3>
                    <p className="sign-in-page-header-description">(Vui lòng dùng tài khoản hệ thống để đăng nhập)</p>
                </div>
                <div className='sign-in-page-form'>
                    <label className='sign-in-page-form-label'>Tên đăng nhập</label>
                    <input className='sign-in-page-form-input' type='text' />
                    <label className='sign-in-page-form-label'>Mật khẩu</label>
                    <input className='sign-in-page-form-input' type='password' />
                    <button type='button' className='sign-in-page-form-submit'>
                        Đăng nhập
                    </button>
                </div>
            </div>
        );
    }
}

export default SignInPage;