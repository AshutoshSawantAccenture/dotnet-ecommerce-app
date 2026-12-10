using ecomm_app.dal_layer.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm_app.dal_layer.UnitOfWork
{
    public interface IUnitOfWork
    {
        public IUserRepository UserRepository { get; }
        public void Commit();
        public void Rollback();
    }
}
